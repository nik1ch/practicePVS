using mpl;
using mpl.eval;

namespace practice
{
    internal static class program
    {
        private static string read_file()
        {
            var outputCopy = Path.Combine(AppContext.BaseDirectory, "input.txt");
            if (File.Exists(outputCopy))
                return File.ReadAllText(outputCopy);

            var localCopy = Path.Combine(Directory.GetCurrentDirectory(), "input.txt");
            if (File.Exists(localCopy))
                return File.ReadAllText(localCopy);

            return string.Empty;
        }

        private static void echo(string input)
        {
            Console.WriteLine($"input: {input}");
            Console.WriteLine();
        }

        private static void test_lex(string input)
        {
            echo(input);
            var lex = new lexer();
            lex.Invoke(input);
            while (true)
            {
                var tok = lex.next();
                switch (tok.what())
                {
                    case token.Eof:
                        Console.WriteLine("eof");
                        return;
                    case token.IntNumber:
                    case token.FloatNumber:
                    case token.Number:
                        Console.Write("number");
                        break;
                    case token.Plus:
                    case token.Minus:
                    case token.Asterisk:
                    case token.Slash:
                        Console.Write("operator");
                        break;
                    case token.ParenOpen:
                    case token.ParenClose:
                        Console.Write("paren");
                        break;
                    default:
                        Console.Write("error");
                        break;
                }
                Console.WriteLine($": '{tok.value()}'");
            }
        }

        private static void test_parser(string input)
        {
            var builder = new mpl.ast.builder();
            var parser = new parser(builder);
            parser.Invoke(input);
            new ast_printer().Run(builder.root());
        }

        private static void print_eval_result(value value)
        {
            Console.WriteLine($"Evaluator returned {value.display()}");
        }

        private static void Main()
        {
            var buffer = read_file();
            var builder = new mpl.ast.builder();
            var parser = new parser(builder);
            parser.Invoke(buffer);

            var root = builder.root();
            if (root == null)
            {
                print_eval_result(new value());
                return;
            }

            print_eval_result(new evaluator().eval(root));
        }
    }
}
