namespace mpl
{
    public struct unary_cast
    {
        public types.type m_exprType;
        public types.type m_opType;
        public types.type m_opToType;
    }

    public struct binary_cast
    {
        public types.type m_exprType;
        public types.type m_lhsType;
        public types.type m_lhsToType;
        public types.type m_rhsType;
        public types.type m_rhsToType;
    }

    public sealed class sema
    {
        private readonly symtab m_symtab = new symtab();
        private readonly symtab.scope m_global;
        private symtab.scope m_cur;
        private ast.func_decl m_curFn;

        public sema()
        {
            m_global = m_symtab.make_scope(null);
        }

        public static bool check_type_compatibility(types.type t1, types.type t2)
        {
            return types.calc_ct(t1, t2) != types.type.Error;
        }

        public static types.type extract_type(ast.node node)
        {
            var typedNode = node as ast.typed;
            if (typedNode == null)
                return types.type.Error;

            return typedNode.type();
        }

        public static types.type literal_type(token lit)
        {
            switch (lit.what())
            {
                case token.IntNumber:
                    return types.type.Int;
                case token.FloatNumber:
                    return types.type.Float;
                case token.KwTrue:
                case token.KwFalse:
                    return types.type.Bool;
                default:
                    return types.type.Error;
            }
        }

        public static types.type keyword_type(token lit)
        {
            switch (lit.what())
            {
                case token.KwInt:
                    return types.type.Int;
                case token.KwFloat:
                    return types.type.Float;
                case token.KwBool:
                    return types.type.Bool;
                default:
                    return types.type.Error;
            }
        }

        public static unary_cast unary_type(ast.node operand, ast.operation op)
        {
            var operandType = extract_type(operand);
            if (op == ast.operation.UnaryNot)
            {
                return new unary_cast
                {
                    m_exprType = types.type.Bool,
                    m_opType = operandType,
                    m_opToType = types.type.Bool
                };
            }

            var resType = types.calc_ct(operandType, operandType);
            return new unary_cast
            {
                m_exprType = resType,
                m_opType = operandType,
                m_opToType = resType
            };
        }

        public static binary_cast binary_type(ast.node lhs, ast.node rhs, ast.operation op)
        {
            var lt = extract_type(lhs);
            var rt = extract_type(rhs);
            var common = types.calc_ct(lt, rt);
            if (is_logical(op))
                common = types.type.Bool;

            var exprType = common;
            if (is_logical(op) || is_relational(op))
                exprType = types.type.Bool;

            return new binary_cast
            {
                m_exprType = exprType,
                m_lhsType = lt,
                m_lhsToType = common,
                m_rhsType = rt,
                m_rhsToType = common
            };
        }

        public static ast.func_decl extract_function(ast.node node)
        {
            if (node.what() != ast.node.IdExpr)
                return null;

            var id = (ast.id_expr)node;
            var declaration = id.declaration();
            if (declaration.what() != ast.node.FunctionDecl)
                return null;

            return (ast.func_decl)declaration;
        }

        public void enter_new_scope()
        {
            if (m_cur == null)
            {
                m_cur = m_global;
                return;
            }

            m_cur = m_symtab.make_scope(m_cur);
        }

        public void exit_scope()
        {
            if (m_cur == null)
                return;

            m_cur = m_cur.m_parent;
        }

        public void record(ast.decl decl)
        {
            if (m_cur == null)
                return;

            m_symtab.record(decl, m_cur);
        }

        public ast.decl lookup(string name)
        {
            if (m_cur == null)
                m_cur = m_global;

            return m_symtab.lookup(name, m_cur, lookup_mode.Unscoped);
        }

        public ast.decl scoped_lookup(string name)
        {
            if (m_cur == null)
                m_cur = m_global;

            return m_symtab.lookup(name, m_cur, lookup_mode.Scoped);
        }

        public void begin_function(ast.func_decl fd)
        {
            m_curFn = fd;
        }

        public void end_function()
        {
            if (m_curFn != null && m_curFn.return_type() == types.type.Error)
                m_curFn.specify_ret(types.type.Void);

            m_curFn = null;
        }

        public bool handle_return(ast.node retExpr)
        {
            if (m_curFn == null)
                return false;

            var retType = types.type.Void;
            if (retExpr != null)
                retType = extract_type(retExpr);
            if (m_curFn.return_type() == types.type.Error)
            {
                m_curFn.specify_ret(retType);
                return true;
            }

            return check_type_compatibility(m_curFn.return_type(), retType);
        }

        private static bool is_logical(ast.operation op)
        {
            return op == ast.operation.LogOr || op == ast.operation.LogAnd;
        }

        private static bool is_relational(ast.operation op)
        {
            switch (op)
            {
                case ast.operation.Equal:
                case ast.operation.NEqual:
                case ast.operation.Less:
                case ast.operation.LessEq:
                case ast.operation.Greater:
                case ast.operation.GreaterEq:
                    return true;
                default:
                    return false;
            }
        }
    }
}
