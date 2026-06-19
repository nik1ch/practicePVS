namespace mpl
{
    public static class types
    {
        public enum type
        {
            Error,
            Void,
            Bool,
            Int,
            Float,
            Function
        }

        public static type calc_ct(type t1, type t2)
        {
            if (t1 == type.Function && t2 == type.Function)
                return type.Error;

            if (t1 == t2)
            {
                if (t1 == type.Bool)
                    return type.Int;

                return t1;
            }

            if ((t1 == type.Int && t2 == type.Bool) || (t1 == type.Bool && t2 == type.Int))
                return type.Int;

            if ((t1 == type.Int && t2 == type.Float) || (t1 == type.Float && t2 == type.Int))
                return type.Float;

            if ((t1 == type.Bool && t2 == type.Float) || (t1 == type.Float && t2 == type.Bool))
                return type.Float;

            return type.Error;
        }
    }
}
