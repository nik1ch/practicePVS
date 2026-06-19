namespace mpl.ast
{
    public abstract class expr : node, typed
    {
        private types.type m_type;

        protected expr(node_kind kind, types.type t = types.type.Error)
            : base(kind)
        {
            m_type = t;
        }

        public types.type type()
        {
            return m_type;
        }

        public void specify_type(types.type t)
        {
            m_type = t;
        }
    }

    public class lit_expr : expr
    {
        private readonly token m_value;

        public lit_expr(token val, types.type t)
            : base(node.LiteralExpr, t)
        {
            m_value = val;
        }

        public token value()
        {
            return m_value;
        }
    }

    public class id_expr : expr
    {
        private readonly decl m_decl;

        public id_expr(decl declaration)
            : base(node.IdExpr, declaration.type())
        {
            m_decl = declaration;
        }

        public decl declaration()
        {
            return m_decl;
        }

        public token name()
        {
            return m_decl.name();
        }
    }

    public class paren_expr : expr
    {
        private readonly List<node> m_children;

        public paren_expr(node internalExpr)
            : base(node.ParenExpr)
        {
            m_children = new List<node> { internalExpr };
            validate(internalExpr);
        }

        public paren_expr(IEnumerable<node> items)
            : base(node.ParenExpr)
        {
            m_children = items.ToList();
            foreach (var item in m_children)
                validate(item);
        }

        public node internal_expr()
        {
            return m_children[0];
        }

        public IReadOnlyList<node> children()
        {
            return m_children;
        }
    }

    public enum operation : byte
    {
        Unknown,
        UnaryNeg,
        UnaryPos,
        Addition,
        Subtraction,
        Multiplication,
        Division,
        UnaryNot,
        Assign,
        Equal,
        NEqual,
        Less,
        Greater,
        LessEq,
        GreaterEq,
        LogAnd,
        LogOr
    }

    public class unary_expr : expr
    {
        private readonly node m_operand;
        private readonly operation m_op;

        public unary_expr(node operand, operation op, types.type t)
            : base(node.UnaryExpr, t)
        {
            m_operand = operand;
            m_op = op;
            validate(operand);
        }

        public node operand()
        {
            return m_operand;
        }

        public operation op()
        {
            return m_op;
        }
    }

    public class binary_expr : expr
    {
        private readonly node m_lhs;
        private readonly node m_rhs;
        private readonly operation m_op;

        public binary_expr(node lhs, node rhs, operation op, types.type t)
            : base(node.BinaryExpr, t)
        {
            m_lhs = lhs;
            m_rhs = rhs;
            m_op = op;
            validate(lhs);
            validate(rhs);
        }

        public node left()
        {
            return m_lhs;
        }

        public node right()
        {
            return m_rhs;
        }

        public operation op()
        {
            return m_op;
        }
    }

    public class call_expr : expr
    {
        private readonly node m_callee;
        private readonly list m_args;

        public call_expr(node callee, list args, types.type t)
            : base(node.CallExpr, t)
        {
            m_callee = callee;
            m_args = args;
            validate(callee);
            validate(args);
        }

        public node callee()
        {
            return m_callee;
        }

        public list args()
        {
            return m_args;
        }
    }

    public class implicit_cast : expr
    {
        private readonly node m_expr;

        public implicit_cast(node expr, types.type t)
            : base(node.ImplicitCast, t)
        {
            m_expr = expr;
            validate(expr);
        }

        public node expr()
        {
            return m_expr;
        }
    }
}
