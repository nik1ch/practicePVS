namespace mpl
{
    public sealed class parser
    {
        private enum precedence : byte
        {
            Assignment,
            LogicalOr,
            LogicalAnd,
            Equality,
            Relational,
            Additive,
            Multiplicative
        }

        private static readonly precedence[] precOrder =
        {
            precedence.Assignment,
            precedence.LogicalOr,
            precedence.LogicalAnd,
            precedence.Equality,
            precedence.Relational,
            precedence.Additive,
            precedence.Multiplicative
        };

        private readonly lexer m_lexer = new lexer();
        private readonly sema m_sema = new sema();
        private readonly ast.builder m_builder;

        public parser(ast.builder builder)
        {
            m_builder = builder;
        }

        public void Invoke(string input)
        {
            m_lexer.Invoke(input);
            program();
        }

        private bool good()
        {
            return m_lexer.peek().what() != token.Eof;
        }

        private void program()
        {
            m_sema.enter_new_scope();
            list(() =>
            {
                if (m_lexer.peek().what() == token.Semicolon)
                {
                    m_lexer.next();
                    return false;
                }

                declaration();
                return true;
            }, token.Eof);
            m_builder.clear_state();
            m_sema.exit_scope();
        }

        private void declaration()
        {
            var next = m_lexer.peek();
            if (next.what() == token.KwVar)
            {
                var_decl();
                if (m_lexer.peek().what() == token.Semicolon)
                    m_lexer.next();
                else
                    error(m_lexer.peek(), "Expected ;");
            }
            else if (next.what() == token.KwFn)
            {
                func_decl();
            }
            else
            {
                var errPos = m_lexer.next();
                error(errPos, "Expected declaration");
            }
        }

        private void func_decl()
        {
            m_lexer.next();
            var name = m_lexer.next();
            if (name.what() != token.Identifier)
            {
                error(name, "Expected function name");
                return;
            }

            var decl = m_builder.prepare_func(name);
            m_sema.record(decl);
            m_sema.begin_function(decl);
            m_sema.enter_new_scope();
            param_list();
            m_builder.specify_func_params(decl);
            if (is_type_name(m_lexer.peek().what()))
            {
                var retType = m_lexer.next();
                decl.specify_ret(sema.keyword_type(retType));
            }
            compound_statement();
            m_builder.complete_func(decl);
            m_sema.end_function();
            m_sema.exit_scope();
        }

        private void param_list()
        {
            if (m_lexer.peek().what() != token.ParenOpen)
            {
                error(m_lexer.peek(), "Expected '(' before parameter list");
                return;
            }

            m_lexer.next();
            list(() =>
            {
                param_decl();
                if (m_lexer.peek().what() == token.Comma)
                {
                    m_lexer.next();
                }
                else if (m_lexer.peek().what() != token.ParenClose)
                {
                    error(m_lexer.peek(), "Expected ',' between parameters");
                }
                return true;
            }, token.ParenClose);

            if (m_lexer.peek().what() != token.ParenClose)
                error(m_lexer.peek(), "Expected ')' after parameter list");
            else
                m_lexer.next();
        }

        private void param_decl()
        {
            var typeName = m_lexer.next();
            if (!is_type_name(typeName.what()))
                error(typeName, "Expected parameter type");

            if (m_lexer.peek().what() != token.Identifier)
            {
                error(m_lexer.peek(), "Expected parameter name");
                return;
            }

            var name = m_lexer.next();
            var param = m_builder.make_param(name, sema.keyword_type(typeName));
            m_sema.record(param);
        }

        private void compound_statement()
        {
            if (m_lexer.peek().what() != token.CurlyOpen)
            {
                error(m_lexer.peek(), "Expected '{' before compound statement");
                return;
            }

            m_lexer.next();
            m_sema.enter_new_scope();
            list(() =>
            {
                if (m_lexer.peek().what() == token.Semicolon)
                {
                    m_lexer.next();
                    return false;
                }

                statement(true);
                return true;
            }, token.CurlyClose);

            if (m_lexer.peek().what() != token.CurlyClose)
                error(m_lexer.peek(), "Expected '}' after compound statement");
            else
                m_lexer.next();

            m_sema.exit_scope();
        }

        private void statement(bool requireSemi)
        {
            var needsSemi = false;
            switch (m_lexer.peek().what())
            {
                case token.KwVar:
                    var_decl();
                    needsSemi = true;
                    break;
                case token.KwRet:
                    return_statement();
                    needsSemi = true;
                    break;
                case token.KwIf:
                    if_statement();
                    break;
                case token.KwWhile:
                    while_statement();
                    break;
                case token.CurlyOpen:
                    compound_statement();
                    break;
                default:
                    expr();
                    needsSemi = true;
                    break;
            }

            if (needsSemi)
            {
                if (m_lexer.peek().what() == token.Semicolon)
                    m_lexer.next();
                else
                    error(m_lexer.peek(), "Expected ';' after statement");
            }
        }

        private void return_statement()
        {
            m_lexer.next();
            if (m_lexer.peek().what() == token.Semicolon)
            {
                m_sema.handle_return(null);
                m_builder.make_empty_ret();
                return;
            }

            expr();
            m_sema.handle_return(m_builder.last());
            m_builder.make_ret();
        }

        private void condition()
        {
            if (m_lexer.peek().what() != token.ParenOpen)
                error(m_lexer.peek(), "Expected '(' before condition");
            else
                m_lexer.next();

            expr();

            if (m_lexer.peek().what() != token.ParenClose)
                error(m_lexer.peek(), "Expected ')' after condition");
            else
                m_lexer.next();
        }

        private void if_statement()
        {
            m_lexer.next();
            condition();
            statement(false);
            var hasElse = false;
            if (m_lexer.peek().what() == token.KwElse)
            {
                m_lexer.next();
                statement(false);
                hasElse = true;
            }
            m_builder.make_if(hasElse);
        }

        private void while_statement()
        {
            m_lexer.next();
            condition();
            statement(false);
            m_builder.make_while();
        }

        private void var_decl()
        {
            m_lexer.next();
            var name = m_lexer.next();
            if (name.what() != token.Identifier)
            {
                error(name, "Expected variable name");
                return;
            }

            var eq = m_lexer.next();
            if (eq.what() != token.EqSign)
            {
                error(eq, "Expected '=' after variable name");
                return;
            }

            expr();
            var variable = m_builder.make_var(name);
            if (variable != null)
                m_sema.record(variable);
        }

        private void expr()
        {
            binary_expr(0);
        }

        private void add_expr()
        {
            mul_expr();
            while (true)
            {
                var next = m_lexer.peek();
                var kind = next.what();

                if (kind != token.Plus && kind != token.Minus)
                    break;

                m_lexer.next();
                mul_expr();
                m_builder.make_binary(binary_op(kind));
            }
        }

        private void mul_expr()
        {
            unary_expr();
            while (true)
            {
                var next = m_lexer.peek();
                var kind = next.what();

                if (kind != token.Asterisk && kind != token.Slash)
                    break;

                m_lexer.next();
                mul_expr();
                m_builder.make_binary(binary_op(kind));
            }
        }

        private void unary_expr()
        {
            var next = m_lexer.peek();
            var unaryOp = unary_op(next.what());

            if (unaryOp == ast.operation.Unknown)
            {
                postfix_expr();
                return;
            }

            m_lexer.next();
            unary_expr();
            m_builder.make_unary(unaryOp);
        }

        private void list(Func<bool> handler, tok_kind breakOn)
        {
            var count = 0;
            while (good())
            {
                if (m_lexer.peek().what() == breakOn)
                    break;

                var before = m_builder.state_size();
                handler();
                var after = m_builder.state_size();
                if (after > before)
                    count += after - before;
            }
            m_builder.make_list(count);
        }

        private void postfix_expr()
        {
            primary_expr();
            while (good())
            {
                if (m_lexer.peek().what() != token.ParenOpen)
                    break;

                m_lexer.next();
                list(() =>
                {
                    expr();
                    if (m_lexer.peek().what() == token.Comma)
                    {
                        m_lexer.next();
                    }
                    else if (m_lexer.peek().what() != token.ParenClose)
                    {
                        error(m_lexer.peek(), "Expected ',' between call arguments");
                    }
                    return true;
                }, token.ParenClose);

                if (m_lexer.peek().what() != token.ParenClose)
                    error(m_lexer.peek(), "Expected ')' after call arguments");
                else
                    m_lexer.next();

                m_builder.make_call();
            }
        }

        private void binary_expr(int precIdx)
        {
            if (precIdx == precOrder.Length)
            {
                unary_expr();
                return;
            }

            var nextIdx = precIdx + 1;
            binary_expr(nextIdx);
            while (good())
            {
                var opKind = m_lexer.peek().what();
                if (!match_precedence(opKind, precOrder[precIdx]))
                    break;

                var op = m_lexer.next();
                binary_expr(nextIdx);
                if (is_assign(binary_op(opKind)))
                    m_builder.make_assign(op);
                else
                    m_builder.make_binary(binary_op(opKind));
            }
        }

        private void error(token at, string msg)
        {
            m_builder.make_error(at, msg);
        }

        private void primary_expr()
        {
            var next = m_lexer.peek();
            var kind = next.what();
            if (kind == token.ParenOpen)
            {
                paren_expr();
            }
            else if (is_literal(kind))
            {
                literal_expr();
            }
            else if (kind == token.Identifier)
            {
                id_expr();
            }
            else
            {
                var errPos = m_lexer.next();
                error(errPos, "Unexpected token");
            }
        }

        private void paren_expr()
        {
            m_lexer.next();
            var stateSize = m_builder.state_size();
            expr();
            var closeParen = m_lexer.peek();
            if (closeParen.what() != token.ParenClose)
            {
                error(closeParen, "Expected )");
                var count = m_builder.state_size() - stateSize;
                m_builder.make_list(count);
                m_builder.make_paren();
            }
            else
            {
                m_lexer.next();
                m_builder.make_paren();
            }
        }

        private void literal_expr()
        {
            var num = m_lexer.next();
            m_builder.make_literal(num);
        }

        private void id_expr()
        {
            var name = m_lexer.next();
            var foundVar = m_sema.lookup(name.value());
            if (foundVar == null)
            {
                error(name, "Undeclared identifier");
                return;
            }

            m_builder.make_id(foundVar);
        }

        private static ast.operation unary_op(tok_kind tk)
        {
            switch (tk)
            {
                case token.Plus:
                    return ast.operation.UnaryPos;
                case token.Minus:
                    return ast.operation.UnaryNeg;
                case token.Exclamation:
                    return ast.operation.UnaryNot;
                default:
                    return ast.operation.Unknown;
            }
        }

        private static ast.operation binary_op(tok_kind tk)
        {
            switch (tk)
            {
                case token.Asterisk:
                    return ast.operation.Multiplication;
                case token.Slash:
                    return ast.operation.Division;
                case token.Plus:
                    return ast.operation.Addition;
                case token.Minus:
                    return ast.operation.Subtraction;

                case token.EqSign:
                    return ast.operation.Assign;
                case token.Eq:
                    return ast.operation.Equal;
                case token.NotEq:
                    return ast.operation.NEqual;
                case token.Less:
                    return ast.operation.Less;
                case token.Greater:
                    return ast.operation.Greater;
                case token.LessEq:
                    return ast.operation.LessEq;
                case token.GreaterEq:
                    return ast.operation.GreaterEq;
                case token.LAnd:
                    return ast.operation.LogAnd;
                case token.LOr:
                    return ast.operation.LogOr;

                default:
                    return ast.operation.Unknown;
            }
        }

        private static bool is_assign(ast.operation op)
        {
            return op == ast.operation.Assign;
        }

        private static bool is_type_name(tok_kind tk)
        {
            return tk == token.KwInt ||
                   tk == token.KwFloat ||
                   tk == token.KwBool;
        }

        private static bool is_literal(tok_kind tk)
        {
            return tk == token.IntNumber ||
                   tk == token.FloatNumber ||
                   tk == token.KwFalse ||
                   tk == token.KwTrue;
        }

        private static bool match_precedence(tok_kind tk, precedence pr)
        {
            switch (pr)
            {
                case precedence.Assignment:
                    return tk == token.EqSign;
                case precedence.LogicalOr:
                    return tk == token.LOr;
                case precedence.LogicalAnd:
                    return tk == token.LAnd;
                case precedence.Equality:
                    return tk == token.Eq || tk == token.NotEq;
                case precedence.Relational:
                    return tk == token.Less ||
                           tk == token.LessEq ||
                           tk == token.Greater ||
                           tk == token.GreaterEq;
                case precedence.Additive:
                    return tk == token.Plus || tk == token.Minus;
                case precedence.Multiplicative:
                    return tk == token.Asterisk || tk == token.Slash;
                default:
                    return false;
            }
        }
    }
}
