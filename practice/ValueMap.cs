namespace mpl.eval
{
    public sealed class value_map
    {
        private readonly Dictionary<ast.decl, value> m_values = new Dictionary<ast.decl, value>();

        public bool contains(ast.decl decl)
        {
            return m_values.ContainsKey(decl);
        }

        public value get(ast.decl decl)
        {
            value val;
            if (m_values.TryGetValue(decl, out val))
                return val;

            return new value();
        }

        public void set(ast.decl decl, value val)
        {
            m_values[decl] = val;
        }
    }
}
