using System.Globalization;

namespace mpl.eval
{
    public readonly struct invalid_type
    {
    }

    public enum value_kind : byte
    {
        Invalid,
        Int,
        Float,
        Bool
    }

    public sealed class value
    {
        private readonly value_kind m_kind;
        private readonly long m_int;
        private readonly double m_float;
        private readonly bool m_bool;

        public value()
        {
            m_kind = value_kind.Invalid;
        }

        public value(long val)
        {
            m_kind = value_kind.Int;
            m_int = val;
        }

        public value(double val)
        {
            m_kind = value_kind.Float;
            m_float = val;
        }

        public value(bool val)
        {
            m_kind = value_kind.Bool;
            m_bool = val;
        }

        public bool valid()
        {
            return m_kind != value_kind.Invalid;
        }

        public bool truthy()
        {
            switch (m_kind)
            {
                case value_kind.Int:
                    return m_int != 0;
                case value_kind.Float:
                    return Math.Abs(m_float) > double.Epsilon;
                case value_kind.Bool:
                    return m_bool;
                default:
                    return false;
            }
        }

        public object raw()
        {
            switch (m_kind)
            {
                case value_kind.Int:
                    return m_int;
                case value_kind.Float:
                    return m_float;
                case value_kind.Bool:
                    return m_bool;
                default:
                    return new invalid_type();
            }
        }

        public value cast_to(types.type type)
        {
            if (!valid())
                return new value();

            switch (type)
            {
                case types.type.Bool:
                    return new value(truthy());
                case types.type.Int:
                    return new value(as_int());
                case types.type.Float:
                    return new value(as_float());
                default:
                    return new value();
            }
        }

        public value unary(ast.operation op)
        {
            if (!valid())
                return new value();

            switch (op)
            {
                case ast.operation.UnaryPos:
                    return copy();
                case ast.operation.UnaryNeg:
                    if (m_kind == value_kind.Bool)
                        return new value();
                    if (m_kind == value_kind.Float)
                        return new value(-m_float);
                    return new value(-as_int());
                case ast.operation.UnaryNot:
                    return new value(!truthy());
                default:
                    return new value();
            }
        }

        public value binary(ast.operation op, value rhs)
        {
            if (!valid() || !rhs.valid())
                return new value();

            var useFloat = m_kind == value_kind.Float || rhs.m_kind == value_kind.Float;
            if (useFloat)
            {
                var l = as_float();
                var r = rhs.as_float();
                switch (op)
                {
                    case ast.operation.Addition:
                        return new value(l + r);
                    case ast.operation.Subtraction:
                        return new value(l - r);
                    case ast.operation.Multiplication:
                        return new value(l * r);
                    case ast.operation.Division:
                        return new value(l / r);
                    case ast.operation.Equal:
                        return new value(l == r);
                    case ast.operation.NEqual:
                        return new value(l != r);
                    case ast.operation.Less:
                        return new value(l < r);
                    case ast.operation.Greater:
                        return new value(l > r);
                    case ast.operation.LessEq:
                        return new value(l <= r);
                    case ast.operation.GreaterEq:
                        return new value(l >= r);
                    case ast.operation.LogAnd:
                        return new value(truthy() && rhs.truthy());
                    case ast.operation.LogOr:
                        return new value(truthy() || rhs.truthy());
                    default:
                        return new value();
                }
            }

            var lhsInt = as_int();
            var rhsInt = rhs.as_int();
            switch (op)
            {
                case ast.operation.Addition:
                    return new value(lhsInt + rhsInt);
                case ast.operation.Subtraction:
                    return new value(lhsInt - rhsInt);
                case ast.operation.Multiplication:
                    return new value(lhsInt * rhsInt);
                case ast.operation.Division:
                    return new value(lhsInt / rhsInt);
                case ast.operation.Equal:
                    return new value(lhsInt == rhsInt);
                case ast.operation.NEqual:
                    return new value(lhsInt != rhsInt);
                case ast.operation.Less:
                    return new value(lhsInt < rhsInt);
                case ast.operation.Greater:
                    return new value(lhsInt > rhsInt);
                case ast.operation.LessEq:
                    return new value(lhsInt <= rhsInt);
                case ast.operation.GreaterEq:
                    return new value(lhsInt >= rhsInt);
                case ast.operation.LogAnd:
                    return new value(truthy() && rhs.truthy());
                case ast.operation.LogOr:
                    return new value(truthy() || rhs.truthy());
                default:
                    return new value();
            }
        }

        public string display()
        {
            switch (m_kind)
            {
                case value_kind.Int:
                    return m_int.ToString(CultureInfo.InvariantCulture);
                case value_kind.Float:
                    return m_float.ToString(CultureInfo.InvariantCulture);
                case value_kind.Bool:
                    if (m_bool)
                        return "True";
                    return "False";
                default:
                    return "<invalid>";
            }
        }

        private value copy()
        {
            switch (m_kind)
            {
                case value_kind.Int:
                    return new value(m_int);
                case value_kind.Float:
                    return new value(m_float);
                case value_kind.Bool:
                    return new value(m_bool);
                default:
                    return new value();
            }
        }

        private long as_int()
        {
            switch (m_kind)
            {
                case value_kind.Int:
                    return m_int;
                case value_kind.Float:
                    return (long)m_float;
                case value_kind.Bool:
                    if (m_bool)
                        return 1L;
                    return 0L;
                default:
                    return 0L;
            }
        }

        private double as_float()
        {
            switch (m_kind)
            {
                case value_kind.Int:
                    return m_int;
                case value_kind.Float:
                    return m_float;
                case value_kind.Bool:
                    if (m_bool)
                        return 1.0;
                    return 0.0;
                default:
                    return 0.0;
            }
        }
    }
}
