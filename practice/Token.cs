namespace mpl
{
    public enum tok_kind : byte
    {
        Error,
        Eof,

        Plus,
        Minus,
        Asterisk,
        Slash,
        ParenOpen,
        ParenClose,
        EqSign,
        Eq,
        Less,
        LessEq,
        Greater,
        GreaterEq,
        LAnd,
        LOr,
        NotEq,
        Exclamation,

        Comma,
        Semicolon,
        CurlyOpen,
        CurlyClose,

        IntNumber,
        FloatNumber,
        Identifier,
        Number,

        KwVar,
        KwTrue,
        KwFalse,
        KwInt,
        KwFloat,
        KwBool,
        KwFn,

        KwRet,
        KwIf,
        KwElse,
        KwWhile
    }

    public sealed class token
    {
        public const tok_kind Error = tok_kind.Error;
        public const tok_kind Eof = tok_kind.Eof;
        public const tok_kind Plus = tok_kind.Plus;
        public const tok_kind Minus = tok_kind.Minus;
        public const tok_kind Asterisk = tok_kind.Asterisk;
        public const tok_kind Slash = tok_kind.Slash;
        public const tok_kind ParenOpen = tok_kind.ParenOpen;
        public const tok_kind ParenClose = tok_kind.ParenClose;
        public const tok_kind EqSign = tok_kind.EqSign;
        public const tok_kind Eq = tok_kind.Eq;
        public const tok_kind Less = tok_kind.Less;
        public const tok_kind LessEq = tok_kind.LessEq;
        public const tok_kind Greater = tok_kind.Greater;
        public const tok_kind GreaterEq = tok_kind.GreaterEq;
        public const tok_kind LAnd = tok_kind.LAnd;
        public const tok_kind LOr = tok_kind.LOr;
        public const tok_kind NotEq = tok_kind.NotEq;
        public const tok_kind Exclamation = tok_kind.Exclamation;
        public const tok_kind Comma = tok_kind.Comma;
        public const tok_kind Semicolon = tok_kind.Semicolon;
        public const tok_kind CurlyOpen = tok_kind.CurlyOpen;
        public const tok_kind CurlyClose = tok_kind.CurlyClose;
        public const tok_kind IntNumber = tok_kind.IntNumber;
        public const tok_kind FloatNumber = tok_kind.FloatNumber;
        public const tok_kind Identifier = tok_kind.Identifier;
        public const tok_kind Number = tok_kind.Number;
        public const tok_kind KwVar = tok_kind.KwVar;
        public const tok_kind KwTrue = tok_kind.KwTrue;
        public const tok_kind KwFalse = tok_kind.KwFalse;
        public const tok_kind KwInt = tok_kind.KwInt;
        public const tok_kind KwFloat = tok_kind.KwFloat;
        public const tok_kind KwBool = tok_kind.KwBool;
        public const tok_kind KwFn = tok_kind.KwFn;
        public const tok_kind KwRet = tok_kind.KwRet;
        public const tok_kind KwIf = tok_kind.KwIf;
        public const tok_kind KwElse = tok_kind.KwElse;
        public const tok_kind KwWhile = tok_kind.KwWhile;

        private readonly string m_value;
        private readonly tok_kind m_tag;

        public token(string val, tok_kind tag)
        {
            m_value = val;
            m_tag = tag;
        }

        public string value()
        {
            return m_value;
        }

        public tok_kind what()
        {
            return m_tag;
        }
    }
}
