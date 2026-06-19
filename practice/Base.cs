namespace mpl.ast
{
    public enum node_kind : byte
    {
        List,

        LiteralExpr,
        IdExpr,
        ParenExpr,
        UnaryExpr,
        BinaryExpr,
        CallExpr,
        ImplicitCast,

        VarDecl,
        ParamDecl,
        FunctionDecl,

        RetStmt,
        IfStmt,
        WhileStmt,
        Error
    }

    public interface typed
    {
        types.type type();
        void specify_type(types.type t);
    }

    public abstract class node
    {
        public const node_kind List = node_kind.List;
        public const node_kind LiteralExpr = node_kind.LiteralExpr;
        public const node_kind IdExpr = node_kind.IdExpr;
        public const node_kind ParenExpr = node_kind.ParenExpr;
        public const node_kind UnaryExpr = node_kind.UnaryExpr;
        public const node_kind BinaryExpr = node_kind.BinaryExpr;
        public const node_kind CallExpr = node_kind.CallExpr;
        public const node_kind ImplicitCast = node_kind.ImplicitCast;
        public const node_kind VarDecl = node_kind.VarDecl;
        public const node_kind ParamDecl = node_kind.ParamDecl;
        public const node_kind FunctionDecl = node_kind.FunctionDecl;
        public const node_kind RetStmt = node_kind.RetStmt;
        public const node_kind IfStmt = node_kind.IfStmt;
        public const node_kind WhileStmt = node_kind.WhileStmt;
        public const node_kind Error = node_kind.Error;

        private readonly node_kind m_kind;
        private bool m_valid;

        protected node(node_kind kind, bool valid = true)
        {
            m_kind = kind;
            m_valid = valid;
        }

        protected void validate(node child)
        {
            if (child == null)
                return;

            if (!child.is_valid())
                m_valid = false;
        }

        public node_kind what()
        {
            return m_kind;
        }

        public bool is_valid()
        {
            return m_valid;
        }
    }

    public sealed class list : node
    {
        private readonly List<node> m_data;

        public list(IEnumerable<node> items)
            : base(node.List)
        {
            m_data = items.ToList();
            foreach (var item in m_data)
                validate(item);
        }

        public void attach(node n)
        {
            m_data.Add(n);
        }

        public IReadOnlyList<node> children()
        {
            return m_data;
        }
    }

    public class error : node
    {
        private readonly token m_at;
        private readonly string m_message;

        public error(token tok, string msg)
            : base(node.Error, false)
        {
            m_at = tok;
            m_message = msg;
        }

        public token at()
        {
            return m_at;
        }

        public string message()
        {
            return m_message;
        }
    }
}
