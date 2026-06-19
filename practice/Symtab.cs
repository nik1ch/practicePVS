namespace mpl
{
    public enum lookup_mode : byte
    {
        Scoped,
        Unscoped
    }

    public sealed class symtab
    {
        public sealed class scope
        {
            public scope m_parent;

            public scope(scope parent)
            {
                m_parent = parent;
            }
        }

        private readonly List<scope> m_scopes = new List<scope>();
        private readonly Dictionary<string, Dictionary<scope, ast.decl>> m_symbols =
            new Dictionary<string, Dictionary<scope, ast.decl>>();

        public scope make_scope(scope parent)
        {
            var newScope = new scope(parent);
            m_scopes.Add(newScope);
            return newScope;
        }

        public void record(ast.decl decl, scope owner)
        {
            var name = decl.name().value();
            if (!m_symbols.TryGetValue(name, out var scopeMap))
            {
                scopeMap = new Dictionary<scope, ast.decl>();
                m_symbols[name] = scopeMap;
            }

            if (!scopeMap.ContainsKey(owner))
                scopeMap[owner] = decl;
        }

        public ast.decl lookup(string name, scope start, lookup_mode mode)
        {
            Dictionary<scope, ast.decl> scopeMap;
            if (!m_symbols.TryGetValue(name, out scopeMap))
                return null;

            var curScope = start;
            while (curScope != null)
            {
                ast.decl symbol;
                if (scopeMap.TryGetValue(curScope, out symbol))
                    return symbol;

                if (mode == lookup_mode.Scoped)
                    break;

                curScope = curScope.m_parent;
            }

            return null;
        }
    }
}
