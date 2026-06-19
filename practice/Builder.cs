namespace mpl.ast
{
    public sealed class builder
    {
        public delegate string error_msg();

        private readonly List<node> m_nodes = new List<node>();
        private readonly List<node> m_state = new List<node>();
        private node m_root;

        public node root()
        {
            return m_root;
        }

        public node last()
        {
            if (m_state.Count == 0)
                return null;

            return m_state[m_state.Count - 1];
        }

        public int state_size()
        {
            return m_state.Count;
        }

        public void clear_state()
        {
            m_state.Clear();
        }

        public void make_paren()
        {
            var internalExpr = extract();
            if (internalExpr != null)
                make(new paren_expr(internalExpr));
        }

        public void make_literal(token value)
        {
            make(new lit_expr(value, mpl.sema.literal_type(value)));
        }

        public void make_id(decl d)
        {
            make(new id_expr(d));
        }

        public void make_unary(operation op)
        {
            var operand = extract();
            if (operand == null)
                return;

            var unaryType = mpl.sema.unary_type(operand, op);
            if (unaryType.m_opType != unaryType.m_opToType)
                operand = wrap_in_cast(operand, unaryType.m_opToType);

            make(new unary_expr(operand, op, unaryType.m_exprType));
        }

        public void make_binary(operation op)
        {
            var rhs = extract();
            var lhs = extract();
            if (lhs == null || rhs == null)
                return;

            var binaryType = mpl.sema.binary_type(lhs, rhs, op);
            if (binaryType.m_lhsType != binaryType.m_lhsToType)
                lhs = wrap_in_cast(lhs, binaryType.m_lhsToType);
            if (binaryType.m_rhsType != binaryType.m_rhsToType)
                rhs = wrap_in_cast(rhs, binaryType.m_rhsToType);

            make(new binary_expr(lhs, rhs, op, binaryType.m_exprType));
        }

        public void make_assign(token op)
        {
            var rhs = extract();
            var lhs = extract();
            if (lhs == null || rhs == null)
                return;

            if (lhs.what() != node.IdExpr)
            {
                if (lhs.what() == node.ParenExpr)
                {
                    var paren = (paren_expr)lhs;
                    var err = own(new error(op, "Expected an identifier"));
                    var replacement = own(new paren_expr(new[] { paren.internal_expr(), err }));
                    lhs = replacement;
                }
                else
                {
                    m_state.Add(lhs);
                    m_root = lhs;
                    make_error(op, "Expected an identifier");
                    make_list(2);
                    lhs = extract();
                    if (lhs == null)
                        return;
                }
            }

            var initType = mpl.sema.extract_type(rhs);
            var varType = mpl.sema.extract_type(lhs);
            if (initType != varType)
                rhs = wrap_in_cast(rhs, varType);

            make(new binary_expr(lhs, rhs, operation.Assign, varType));
        }

        public decl make_var(token name)
        {
            var init = extract();
            if (init == null)
                return null;

            make(new var_decl(name, init, mpl.sema.extract_type(init)));
            if (m_root == null)
                return null;

            return (decl)m_root;
        }

        public decl make_param(token name, types.type t)
        {
            make(new param_decl(name, t));
            if (m_root == null)
                throw new InvalidOperationException();

            return (decl)m_root;
        }

        public func_decl prepare_func(token name)
        {
            make(new func_decl(name));
            if (m_root == null)
                throw new InvalidOperationException();

            return (func_decl)m_root;
        }

        public void specify_func_params(func_decl decl)
        {
            var paramsList = last() as list;
            if (paramsList != null)
                decl.specify_params(paramsList);
        }

        public void complete_func(func_decl decl)
        {
            var body = extract();
            var paramsNode = extract();
            var paramList = paramsNode as list;
            var bodyList = body as list;
            if (paramList != null && bodyList != null)
                decl.complete(paramList, bodyList);
        }

        public void make_empty_ret()
        {
            make(new ret_stmt(null));
        }

        public void make_ret()
        {
            make(new ret_stmt(extract()));
        }

        public void make_if(bool hasElse)
        {
            var errors = new List<node>();

            node falseBranch = null;
            if (hasElse)
                falseBranch = extract_branch(errors);

            var trueBranch = extract_branch(errors);
            var condition = extract_branch(errors);
            if (condition != null && trueBranch != null)
                make(new if_stmt(condition, trueBranch, falseBranch));

            for (var idx = errors.Count - 1; idx >= 0; --idx)
            {
                m_state.Add(errors[idx]);
                m_root = errors[idx];
            }
        }

        public void make_while()
        {
            var body = extract();
            var condition = extract();
            if (condition != null && body != null)
                make(new while_stmt(condition, body));
        }

        public void make_call()
        {
            var args = extract();
            var callee = extract();
            var callArgs = args as list;
            if (callee == null || callArgs == null)
                return;

            var func = mpl.sema.extract_function(callee);
            if (func == null)
            {
                make(new call_expr(callee, callArgs, types.type.Error));
                return;
            }

            var items = new List<node>();
            var paramsList = func.params_list();
            var argCount = callArgs.children().Count;
            var paramCount = paramsList.children().Count;
            for (var idx = 0; idx < argCount; ++idx)
            {
                var item = callArgs.children()[idx];
                if (idx < paramCount)
                {
                    var param = paramsList.children()[idx] as param_decl;
                    if (param != null)
                    {
                        var argType = mpl.sema.extract_type(item);
                        if (argType != param.type())
                            item = wrap_in_cast(item, param.type());
                    }
                }
                items.Add(item);
            }

            var convertedArgs = own(new list(items));
            make(new call_expr(callee, convertedArgs, func.return_type()));
        }

        public void make_list(int count)
        {
            var availableSz = m_state.Count;
            if (availableSz < count)
                return;

            var startPos = availableSz - count;
            var items = m_state.Skip(startPos).ToList();
            m_state.RemoveRange(startPos, count);
            make(new list(items));
        }

        public void make_error(token at, string message)
        {
            make(new error(at, message));
        }

        private void make(node node)
        {
            var newNode = own(node);
            m_state.Add(newNode);
            m_root = newNode;
        }

        private T own<T>(T node) where T : node
        {
            m_nodes.Add(node);
            return node;
        }

        private node extract()
        {
            if (m_state.Count == 0)
                return null;

            var item = m_state[m_state.Count - 1];
            m_state.RemoveAt(m_state.Count - 1);
            return item;
        }

        private node wrap_in_cast(node node, types.type to)
        {
            return own(new implicit_cast(node, to));
        }

        private node extract_branch(List<node> errors)
        {
            while (true)
            {
                var lastNode = last();
                if (lastNode == null)
                    break;

                if (lastNode.what() != node.Error)
                    break;

                var item = extract();
                if (item != null)
                    errors.Add(item);
            }

            return extract();
        }
    }
}
