namespace mpl
{
    public sealed class lexer
    {
        private string m_buffer = string.Empty;
        private int m_start;
        private int m_end;
        private token m_preview;

        private static readonly Dictionary<string, tok_kind> keywords = new Dictionary<string, tok_kind>()
        {
            ["var"] = token.KwVar,
            ["fn"] = token.KwFn,
            ["int"] = token.KwInt,
            ["float"] = token.KwFloat,
            ["bool"] = token.KwBool,
            ["true"] = token.KwTrue,
            ["false"] = token.KwFalse,
            ["return"] = token.KwRet,
            ["if"] = token.KwIf,
            ["else"] = token.KwElse,
            ["while"] = token.KwWhile
        };

        public void Invoke(string input)
        {
            m_buffer = input;
            m_start = 0;
            m_end = 0;
            m_preview = null;
            skip_spaces();
        }

        public token next()
        {
            var token = peek();
            m_preview = null;
            return token;
        }

        public token peek()
        {
            if (m_preview != null)
                return m_preview;

            if (!good())
                return consume(token.Eof);

            var next = peek_char();

            if (is_id_start(next))
                return identifier();
            if (is_digit(next))
                return number();
            if (is_operator(next))
                return op();
            if (is_separator(next))
                return punctuation();

            return consume(token.Error);
        }

        private bool good()
        {
            return m_end < m_buffer.Length;
        }

        private char peek_char()
        {
            if (good())
                return m_buffer[m_end];

            return '\0';
        }

        private void advance()
        {
            if (good())
                ++m_end;
        }

        private string read_str()
        {
            return m_buffer.Substring(m_start, m_end - m_start);
        }

        private void skip_spaces()
        {
            while (good() && is_blank(peek_char()))
                advance();
            m_start = m_end;
        }

        private token consume(tok_kind kind)
        {
            if (kind == token.Error)
            {
                while (!is_separator(peek_char()))
                    advance();
            }

            var tokStr = read_str();
            if (kind == token.Identifier)
                kind = lookup_keywords(tokStr);

            var val = string.Empty;
            if (kind != token.Eof)
                val = tokStr;

            skip_spaces();
            m_preview = new token(val, kind);
            return m_preview;
        }

        private token punctuation()
        {
            var next = peek_char();
            advance();
            var res = token.Error;
            switch (next)
            {
                case '(':
                    res = token.ParenOpen;
                    break;
                case ')':
                    res = token.ParenClose;
                    break;
                case ';':
                    res = token.Semicolon;
                    break;
                case ',':
                    res = token.Comma;
                    break;
                case '{':
                    res = token.CurlyOpen;
                    break;
                case '}':
                    res = token.CurlyClose;
                    break;
            }
            return consume(res);
        }

        private token op()
        {
            var next = peek_char();
            advance();
            var res = token.Error;
            switch (next)
            {
                case '+':
                    res = token.Plus;
                    break;
                case '-':
                    res = token.Minus;
                    break;
                case '*':
                    res = token.Asterisk;
                    break;
                case '/':
                    res = token.Slash;
                    break;
                case '=':
                    if (peek_char() == '=')
                    {
                        advance();
                        res = token.Eq;
                    }
                    else
                    {
                        res = token.EqSign;
                    }
                    break;
                case '<':
                    if (peek_char() == '=')
                    {
                        advance();
                        res = token.LessEq;
                    }
                    else
                    {
                        res = token.Less;
                    }
                    break;
                case '>':
                    if (peek_char() == '=')
                    {
                        advance();
                        res = token.GreaterEq;
                    }
                    else
                    {
                        res = token.Greater;
                    }
                    break;
                case '!':
                    if (peek_char() == '=')
                    {
                        advance();
                        res = token.NotEq;
                    }
                    else
                    {
                        res = token.Exclamation;
                    }
                    break;
                case '&':
                    if (peek_char() == '&')
                    {
                        advance();
                        res = token.LAnd;
                    }
                    break;
                case '|':
                    if (peek_char() == '|')
                    {
                        advance();
                        res = token.LOr;
                    }
                    break;
            }
            return consume(res);
        }

        private token number()
        {
            var res = token.IntNumber;
            while (good())
            {
                var next = peek_char();
                if (is_separator(next))
                    break;
                if (is_digit(next))
                {
                    advance();
                    continue;
                }
                if (is_dot(next) && res == token.IntNumber)
                {
                    res = token.FloatNumber;
                    advance();
                    continue;
                }

                advance();
                res = token.Error;
            }
            return consume(res);
        }

        private token identifier()
        {
            var res = token.Identifier;
            while (good())
            {
                var next = peek_char();
                if (is_separator(next))
                    break;
                advance();
                if (is_id_char(next))
                    continue;
                res = token.Error;
            }
            return consume(res);
        }

        private static tok_kind lookup_keywords(string name)
        {
            tok_kind kind;
            if (keywords.TryGetValue(name, out kind))
                return kind;

            return token.Identifier;
        }

        private static bool is_in_range(char c, IEnumerable<char> values)
        {
            return values.Contains(c);
        }

        private static bool is_blank(char c)
        {
            return is_in_range(c, new[] { '\n', '\t', ' ', '\f', '\v', '\r', '\0' });
        }

        private static bool is_operator(char c)
        {
            return is_in_range(c, new[] { '+', '-', '*', '/', '=', '<', '>', '!', '&', '|' });
        }

        private static bool is_comma(char c)
        {
            return c == ',';
        }

        private static bool is_curly_open(char c)
        {
            return c == '{';
        }

        private static bool is_curly_close(char c)
        {
            return c == '}';
        }

        private static bool is_digit(char c)
        {
            return c >= '0' && c <= '9';
        }

        private static bool is_id_start(char c)
        {
            return (c >= 'a' && c <= 'z') ||
                   (c >= 'A' && c <= 'Z') ||
                   c == '_';
        }

        private static bool is_id_char(char c)
        {
            return is_id_start(c) || is_digit(c);
        }

        private static bool is_paren_open(char c)
        {
            return c == '(';
        }

        private static bool is_dot(char c)
        {
            return c == '.';
        }

        private static bool is_paren_close(char c)
        {
            return c == ')';
        }

        private static bool is_paren(char c)
        {
            return is_paren_open(c) || is_paren_close(c);
        }

        private static bool is_semi(char c)
        {
            return c == ';';
        }

        private static bool is_separator(char c)
        {
            return is_paren(c) ||
                   is_blank(c) ||
                   is_operator(c) ||
                   is_semi(c) ||
                   is_comma(c) ||
                   is_curly_open(c) ||
                   is_curly_close(c);
        }
    }
}
