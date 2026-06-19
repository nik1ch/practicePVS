namespace mpl.ast
{
    public class ret_stmt : node
    {
        private readonly node m_retExpr;

        public ret_stmt(node retExpr)
            : base(node.RetStmt)
        {
            m_retExpr = retExpr;
            validate(retExpr);
        }

        public node ret_expr()
        {
            return m_retExpr;
        }
    }

    public class if_stmt : node
    {
        private readonly node m_condition;
        private readonly node m_trueBranch;
        private readonly node m_falseBranch;

        public if_stmt(node cond, node trueBranch, node falseBranch)
            : base(node.IfStmt)
        {
            m_condition = cond;
            m_trueBranch = trueBranch;
            m_falseBranch = falseBranch;
            validate(cond);
            validate(trueBranch);
            validate(falseBranch);
        }

        public node condition()
        {
            return m_condition;
        }

        public node true_branch()
        {
            return m_trueBranch;
        }

        public node false_branch()
        {
            return m_falseBranch;
        }
    }

    public class while_stmt : node
    {
        private readonly node m_condition;
        private readonly node m_body;

        public while_stmt(node cond, node body)
            : base(node.WhileStmt)
        {
            m_condition = cond;
            m_body = body;
            validate(cond);
            validate(body);
        }

        public node condition()
        {
            return m_condition;
        }

        public node body()
        {
            return m_body;
        }
    }
}
