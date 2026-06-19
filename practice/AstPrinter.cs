using mpl.ast;

namespace practice
{
    internal sealed class ast_printer : visitor
    {
        private readonly List<int> m_indetations = new List<int>();

        public void Run(node node)
        {
            m_indetations.Clear();
            Invoke(node);
        }

        protected override bool preview(lit_expr expr)
        {
            indent();
            Console.Write($"literal '{expr.value().value()}'");
            print_type(expr);
            Console.WriteLine();
            return true;
        }

        protected override bool preview(paren_expr expr)
        {
            indent();
            Console.Write("paren");
            print_errors(expr);
            Console.WriteLine();
            m_indetations.Add(expr.children().Count);
            return true;
        }

        protected override bool preview(unary_expr expr)
        {
            indent();
            Console.Write("unary '");
            switch (expr.op())
            {
                case operation.UnaryPos:
                    Console.Write("+");
                    break;
                case operation.UnaryNeg:
                    Console.Write("-");
                    break;
                case operation.UnaryNot:
                    Console.Write("!");
                    break;
                default:
                    Console.Write("unknown");
                    break;
            }
            Console.Write("'");
            print_errors(expr);
            Console.WriteLine();
            m_indetations.Add(1);
            return true;
        }

        protected override bool preview(binary_expr expr)
        {
            indent();
            if (expr.op() == operation.Assign)
                Console.Write("assign '");
            else
                Console.Write("binary '");

            switch (expr.op())
            {
                case operation.Assign:
                    Console.Write("=");
                    break;
                case operation.Addition:
                    Console.Write("+");
                    break;
                case operation.Subtraction:
                    Console.Write("-");
                    break;
                case operation.Multiplication:
                    Console.Write("*");
                    break;
                case operation.Division:
                    Console.Write("/");
                    break;
                case operation.Less:
                    Console.Write("<");
                    break;
                case operation.Greater:
                    Console.Write(">");
                    break;
                case operation.LessEq:
                    Console.Write("<=");
                    break;
                case operation.GreaterEq:
                    Console.Write(">=");
                    break;
                case operation.Equal:
                    Console.Write("==");
                    break;
                case operation.NEqual:
                    Console.Write("!=");
                    break;
                case operation.LogAnd:
                    Console.Write("&&");
                    break;
                case operation.LogOr:
                    Console.Write("||");
                    break;
                default:
                    Console.Write("unknown");
                    break;
            }
            Console.Write("'");
            print_type(expr);
            Console.WriteLine();
            m_indetations.Add(2);
            return true;
        }

        protected override bool preview(list list)
        {
            indent();
            Console.Write("list");
            print_errors(list);
            Console.WriteLine();
            m_indetations.Add(list.children().Count);
            return true;
        }

        protected override bool preview(id_expr expr)
        {
            indent();
            Console.Write($"id '{expr.name().value()}' [");
            print_address(expr.declaration());
            Console.Write("]");
            print_type(expr);
            Console.WriteLine();
            return true;
        }

        protected override bool preview(call_expr expr)
        {
            indent();
            Console.Write("call");
            print_type(expr);
            Console.WriteLine();
            m_indetations.Add(2);
            return true;
        }

        protected override bool preview(implicit_cast expr)
        {
            indent();
            Console.Write("implicit-cast");
            print_type(expr);
            Console.WriteLine();
            m_indetations.Add(1);
            return true;
        }

        protected override bool preview(var_decl decl)
        {
            indent();
            Console.Write($"variable '{decl.name().value()}' [");
            print_address(decl);
            Console.Write("]");
            print_type(decl);
            Console.WriteLine();
            m_indetations.Add(1);
            return true;
        }

        protected override bool preview(param_decl decl)
        {
            indent();
            Console.Write($"param '{decl.name().value()}' [");
            print_address(decl);
            Console.Write("]");
            print_type(decl);
            Console.WriteLine();
            return true;
        }

        protected override bool preview(func_decl decl)
        {
            indent();
            Console.Write($"function '{decl.name().value()}' [");
            print_address(decl);
            Console.Write($"] returns {type_name(decl.return_type())}");
            print_errors(decl);
            Console.WriteLine();
            m_indetations.Add(2);
            return true;
        }

        protected override bool preview(ret_stmt stmt)
        {
            indent();
            Console.Write("return");
            print_errors(stmt);
            Console.WriteLine();
            if (stmt.ret_expr() != null)
                m_indetations.Add(1);
            return true;
        }

        protected override bool preview(if_stmt stmt)
        {
            indent();
            Console.Write("if");
            print_errors(stmt);
            Console.WriteLine();
            if (stmt.false_branch() != null)
                m_indetations.Add(3);
            else
                m_indetations.Add(2);
            return true;
        }

        protected override bool preview(while_stmt stmt)
        {
            indent();
            Console.Write("while");
            print_errors(stmt);
            Console.WriteLine();
            m_indetations.Add(2);
            return true;
        }

        protected override bool preview(error err)
        {
            indent();
            Console.Write($"error: '{err.message()}'");
            if (!string.IsNullOrEmpty(err.at().value()))
                Console.Write($" at {err.at().value()}");
            Console.WriteLine();
            return true;
        }

        private static void print_errors(node node)
        {
            if (!node.is_valid())
                Console.Write(" has-errors");
        }

        private static void print_type(typed typed)
        {
            Console.Write($" {type_name(typed.type())}");
        }

        private static void print_address(object obj)
        {
            Console.Write(obj.GetHashCode().ToString("X"));
        }

        private static string type_name(mpl.types.type type)
        {
            switch (type)
            {
                case mpl.types.type.Void:
                    return "void";
                case mpl.types.type.Bool:
                    return "bool";
                case mpl.types.type.Int:
                    return "int";
                case mpl.types.type.Float:
                    return "float";
                case mpl.types.type.Function:
                    return "func";
                default:
                    return "error";
            }
        }

        private void indent()
        {
            while (m_indetations.Count > 0)
            {
                if (m_indetations[m_indetations.Count - 1] != 0)
                    break;
                m_indetations.RemoveAt(m_indetations.Count - 1);
            }

            if (m_indetations.Count == 0)
                return;

            m_indetations[m_indetations.Count - 1]--;
            for (var idx = 0; idx < m_indetations.Count; ++idx)
            {
                if (idx != m_indetations.Count - 1)
                    print_parent(m_indetations[idx]);
                else
                    print_child(m_indetations[idx]);
            }
        }

        private static void print_parent(int count)
        {
            if (count == 0)
                Console.Write("  ");
            else
                Console.Write("| ");
        }

        private static void print_child(int count)
        {
            if (count == 0)
                Console.Write("`-");
            else
                Console.Write("|-");
        }
    }
}
