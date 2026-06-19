namespace mpl.ast
{
    public abstract class visitor
    {
        public void Invoke(node n)
        {
            visit_root(n);
        }

        protected virtual bool preview(lit_expr expr)
        {
            return true;
        }

        protected virtual bool preview(id_expr expr)
        {
            return true;
        }

        protected virtual bool preview(paren_expr expr)
        {
            return true;
        }

        protected virtual bool preview(unary_expr expr)
        {
            return true;
        }

        protected virtual bool preview(binary_expr expr)
        {
            return true;
        }

        protected virtual bool preview(call_expr expr)
        {
            return true;
        }

        protected virtual bool preview(implicit_cast expr)
        {
            return true;
        }

        protected virtual bool preview(var_decl decl)
        {
            return true;
        }

        protected virtual bool preview(param_decl decl)
        {
            return true;
        }

        protected virtual bool preview(func_decl decl)
        {
            return true;
        }

        protected virtual bool preview(ret_stmt stmt)
        {
            return true;
        }

        protected virtual bool preview(if_stmt stmt)
        {
            return true;
        }

        protected virtual bool preview(while_stmt stmt)
        {
            return true;
        }

        protected virtual bool preview(list list)
        {
            return true;
        }

        protected virtual bool preview(error err)
        {
            return true;
        }

        protected virtual void visit(lit_expr expr) { }
        protected virtual void visit(id_expr expr) { }
        protected virtual void visit(paren_expr expr) { }
        protected virtual void visit(unary_expr expr) { }
        protected virtual void visit(binary_expr expr) { }
        protected virtual void visit(call_expr expr) { }
        protected virtual void visit(implicit_cast expr) { }
        protected virtual void visit(var_decl decl) { }
        protected virtual void visit(param_decl decl) { }
        protected virtual void visit(func_decl decl) { }
        protected virtual void visit(ret_stmt stmt) { }
        protected virtual void visit(if_stmt stmt) { }
        protected virtual void visit(while_stmt stmt) { }
        protected virtual void visit(list list) { }
        protected virtual void visit(error err) { }

        private void visit_impl(lit_expr e)
        {
            preview(e);
            visit(e);
        }

        private void visit_impl(id_expr e)
        {
            preview(e);
            visit(e);
        }

        private void visit_impl(paren_expr e)
        {
            if (preview(e))
            {
                foreach (var item in e.children())
                    visit_root(item);
            }
            visit(e);
        }

        private void visit_impl(unary_expr e)
        {
            if (preview(e))
                visit_root(e.operand());
            visit(e);
        }

        private void visit_impl(binary_expr e)
        {
            if (preview(e))
            {
                visit_root(e.left());
                visit_root(e.right());
            }
            visit(e);
        }

        private void visit_impl(call_expr e)
        {
            if (preview(e))
            {
                visit_root(e.callee());
                visit_root(e.args());
            }
            visit(e);
        }

        private void visit_impl(implicit_cast e)
        {
            if (preview(e))
                visit_root(e.expr());
            visit(e);
        }

        private void visit_impl(var_decl v)
        {
            if (preview(v))
                visit_root(v.initialiser());
            visit(v);
        }

        private void visit_impl(param_decl p)
        {
            preview(p);
            visit(p);
        }

        private void visit_impl(func_decl f)
        {
            if (preview(f))
            {
                visit_root(f.params_list());
                visit_root(f.body());
            }
            visit(f);
        }

        private void visit_impl(ret_stmt r)
        {
            if (preview(r))
                visit_root(r.ret_expr());
            visit(r);
        }

        private void visit_impl(if_stmt i)
        {
            if (preview(i))
            {
                visit_root(i.condition());
                visit_root(i.true_branch());
                visit_root(i.false_branch());
            }
            visit(i);
        }

        private void visit_impl(while_stmt w)
        {
            if (preview(w))
            {
                visit_root(w.condition());
                visit_root(w.body());
            }
            visit(w);
        }

        private void visit_impl(list l)
        {
            if (preview(l))
            {
                foreach (var item in l.children())
                    visit_root(item);
            }
            visit(l);
        }

        private void visit_impl(error e)
        {
            preview(e);
            visit(e);
        }

        protected void visit_root(node n)
        {
            if (n == null)
                return;

            switch (n.what())
            {
                case node_kind.LiteralExpr:
                    visit_impl((lit_expr)n);
                    break;
                case node_kind.ParenExpr:
                    visit_impl((paren_expr)n);
                    break;
                case node_kind.UnaryExpr:
                    visit_impl((unary_expr)n);
                    break;
                case node_kind.BinaryExpr:
                    visit_impl((binary_expr)n);
                    break;
                case node_kind.CallExpr:
                    visit_impl((call_expr)n);
                    break;
                case node_kind.ImplicitCast:
                    visit_impl((implicit_cast)n);
                    break;
                case node_kind.IdExpr:
                    visit_impl((id_expr)n);
                    break;
                case node_kind.VarDecl:
                    visit_impl((var_decl)n);
                    break;
                case node_kind.ParamDecl:
                    visit_impl((param_decl)n);
                    break;
                case node_kind.FunctionDecl:
                    visit_impl((func_decl)n);
                    break;
                case node_kind.RetStmt:
                    visit_impl((ret_stmt)n);
                    break;
                case node_kind.IfStmt:
                    visit_impl((if_stmt)n);
                    break;
                case node_kind.WhileStmt:
                    visit_impl((while_stmt)n);
                    break;
                case node_kind.Error:
                    visit_impl((error)n);
                    break;
                case node_kind.List:
                    visit_impl((list)n);
                    break;
            }
        }
    }
}
