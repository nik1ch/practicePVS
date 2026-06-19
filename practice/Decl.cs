namespace mpl.ast
{
    public class decl : node, typed
    {
        private readonly token m_name;
        private types.type m_type;

        public decl(node_kind kind, token name, types.type t)
            : base(kind)
        {
            m_name = name;
            m_type = t;
        }

        public token name()
        {
            return m_name;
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

    public class var_decl : decl
    {
        private readonly node m_init;

        public var_decl(token name, node init, types.type t)
            : base(node.VarDecl, name, t)
        {
            m_init = init;
            validate(init);
        }

        public node initialiser()
        {
            return m_init;
        }
    }

    public class param_decl : decl
    {
        public param_decl(token name, types.type t)
            : base(node.ParamDecl, name, t)
        {
        }
    }

    public class func_decl : decl
    {
        private list m_params;
        private list m_body;
        private types.type m_retType = types.type.Error;

        public func_decl(token name)
            : base(node.FunctionDecl, name, types.type.Function)
        {
        }

        public void specify_params(list paramsList)
        {
            m_params = paramsList;
            validate(paramsList);
        }

        public void complete(list paramsList, list body)
        {
            specify_params(paramsList);
            m_body = body;
            validate(body);
        }

        public list params_list()
        {
            if (m_params == null)
                return new list(Array.Empty<node>());

            return m_params;
        }

        public list body()
        {
            if (m_body == null)
                return new list(Array.Empty<node>());

            return m_body;
        }

        public types.type return_type()
        {
            return m_retType;
        }

        public void specify_ret(types.type t)
        {
            m_retType = t;
        }
    }
}
