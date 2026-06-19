using System.Globalization;

namespace mpl.eval
{
    public sealed class evaluator : ast.visitor
    {
        private readonly List<value> m_evalStack = new List<value>();
        private readonly List<value_map> m_callStack = new List<value_map>();
        private bool m_returned;

        public evaluator()
        {
            m_callStack.Add(new value_map());
        }

        public value eval(ast.node root)
        {
            m_evalStack.Clear();
            m_returned = false;
            if (root.what() == ast.node_kind.List)
                return eval_program((ast.list)root);

            return eval_node(root);
        }

        protected override bool preview(ast.list list)
        {
            exec_list(list);
            return false;
        }

        protected override bool preview(ast.func_decl decl)
        {
            return false;
        }

        protected override bool preview(ast.param_decl decl)
        {
            return false;
        }

        protected override bool preview(ast.var_decl decl)
        {
            var val = eval_node(decl.initialiser()).cast_to(decl.type());
            set_value(decl, val);
            return false;
        }

        protected override bool preview(ast.ret_stmt stmt)
        {
            var retExpr = stmt.ret_expr();
            if (retExpr != null)
            {
                push_value(eval_node(retExpr));
            }
            else
            {
                push_value(new value());
            }

            m_returned = true;
            return false;
        }

        protected override bool preview(ast.if_stmt stmt)
        {
            if (eval_node(stmt.condition()).truthy())
            {
                var result = eval_node(stmt.true_branch());
                if (m_returned)
                    push_value(result);
            }
            else
            {
                var falseBranch = stmt.false_branch();
                if (falseBranch != null)
                {
                    var result = eval_node(falseBranch);
                    if (m_returned)
                        push_value(result);
                }
            }
            return false;
        }

        protected override bool preview(ast.while_stmt stmt)
        {
            while (!m_returned && eval_node(stmt.condition()).truthy())
            {
                var result = eval_node(stmt.body());
                if (m_returned)
                    push_value(result);
            }
            return false;
        }

        protected override bool preview(ast.id_expr expr)
        {
            push_value(get_value(expr.declaration()));
            return false;
        }

        protected override bool preview(ast.lit_expr expr)
        {
            push_value(literal_value(expr.value()));
            return false;
        }

        protected override bool preview(ast.binary_expr expr)
        {
            if (expr.op() != ast.operation.Assign)
                return true;

            var target = assign_target(expr.left());
            var val = eval_node(expr.right());
            if (target != null)
            {
                val = val.cast_to(target.type());
                set_value(target, val);
            }
            push_value(val);
            return false;
        }

        protected override bool preview(ast.call_expr expr)
        {
            var func = sema.extract_function(expr.callee());
            if (func == null)
            {
                push_value(new value());
                return false;
            }

            push_value(eval_function(func, expr.args()));
            return false;
        }

        protected override void visit(ast.unary_expr expr)
        {
            push_value(pop_value().unary(expr.op()).cast_to(expr.type()));
        }

        protected override void visit(ast.binary_expr expr)
        {
            if (expr.op() == ast.operation.Assign)
                return;

            var rhs = pop_value();
            var lhs = pop_value();
            push_value(lhs.binary(expr.op(), rhs).cast_to(expr.type()));
        }

        protected override void visit(ast.implicit_cast expr)
        {
            push_value(pop_value().cast_to(expr.type()));
        }

        private value eval_node(ast.node node)
        {
            var before = m_evalStack.Count;
            Invoke(node);
            if (m_evalStack.Count > before)
                return pop_value();

            return new value();
        }

        private value eval_function(ast.func_decl decl, ast.list args)
        {
            var values = new List<value>();
            foreach (var arg in args.children())
                values.Add(eval_node(arg));

            return eval_function(decl, values);
        }

        private value eval_function(ast.func_decl decl, IReadOnlyList<value> args)
        {
            m_callStack.Add(new value_map());

            var paramsList = decl.params_list();
            var paramCount = paramsList.children().Count;
            for (var idx = 0; idx < paramCount && idx < args.Count; ++idx)
            {
                var param = (ast.param_decl)paramsList.children()[idx];
                set_value(param, args[idx].cast_to(param.type()));
            }

            var outerReturned = m_returned;
            m_returned = false;
            exec_list(decl.body());
            var result = pop_value();
            m_returned = outerReturned;

            m_callStack.RemoveAt(m_callStack.Count - 1);
            return result.cast_to(decl.return_type());
        }

        private value eval_program(ast.list root)
        {
            foreach (var node in root.children())
            {
                if (node.what() == ast.node_kind.VarDecl)
                    eval_node(node);
            }

            var main = find_function(root, "_main");
            if (main == null)
                return new value();

            return eval_function(main, Array.Empty<value>());
        }

        private void exec_list(ast.list list)
        {
            foreach (var node in list.children())
            {
                if (m_returned)
                    break;

                var result = eval_node(node);
                if (m_returned)
                {
                    push_value(result);
                    break;
                }
            }
        }

        private ast.func_decl find_function(ast.list list, string name)
        {
            foreach (var node in list.children())
            {
                if (node.what() != ast.node_kind.FunctionDecl)
                    continue;

                var func = (ast.func_decl)node;
                if (func.name().value() == name)
                    return func;
            }
            return null;
        }

        private ast.decl assign_target(ast.node node)
        {
            if (node.what() == ast.node_kind.IdExpr)
                return ((ast.id_expr)node).declaration();

            if (node.what() == ast.node_kind.ImplicitCast)
                return assign_target(((ast.implicit_cast)node).expr());

            if (node.what() == ast.node_kind.ParenExpr)
                return assign_target(((ast.paren_expr)node).internal_expr());

            return null;
        }

        private value pop_value()
        {
            if (m_evalStack.Count == 0)
                return new value();

            var result = m_evalStack[m_evalStack.Count - 1];
            m_evalStack.RemoveAt(m_evalStack.Count - 1);
            return result;
        }

        private void push_value(value val)
        {
            m_evalStack.Add(val);
        }

        private value get_value(ast.decl decl)
        {
            for (var idx = m_callStack.Count - 1; idx >= 0; --idx)
            {
                if (m_callStack[idx].contains(decl))
                    return m_callStack[idx].get(decl);
            }
            return new value();
        }

        private void set_value(ast.decl decl, value val)
        {
            for (var idx = m_callStack.Count - 1; idx >= 0; --idx)
            {
                if (m_callStack[idx].contains(decl))
                {
                    m_callStack[idx].set(decl, val);
                    return;
                }
            }
            m_callStack[m_callStack.Count - 1].set(decl, val);
        }

        private static value literal_value(token tok)
        {
            switch (tok.what())
            {
                case token.KwTrue:
                    return new value(true);
                case token.KwFalse:
                    return new value(false);
                case token.IntNumber:
                    long result;
                    if (long.TryParse(tok.value(), NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
                        return new value(result);
                    return new value();
                case token.FloatNumber:
                    double floatResult;
                    if (double.TryParse(tok.value(), NumberStyles.Float, CultureInfo.InvariantCulture, out floatResult))
                        return new value(floatResult);
                    return new value();
                default:
                    return new value();
            }
        }
    }
}
