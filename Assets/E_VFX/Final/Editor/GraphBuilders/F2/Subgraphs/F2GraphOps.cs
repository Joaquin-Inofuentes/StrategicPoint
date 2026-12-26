// VFXFinal · WP-17 · contrato v2-SP
// Atajos para armar subgrafos con el DSL público (SgGraph / SgNode / SgPort). Cada operación crea un nodo en el grupo abierto;
// los argumentos pueden ser un puerto o un número (se escribe como constante en el slot, sin crear nodo).
using DaVinci.VFXFinal.GraphAuthoring;

namespace DaVinci.VFXFinal.Editor.F2
{
    /// <summary>Un operando: puerto o constante.</summary>
    public readonly struct F2Value
    {
        private readonly SgPort _port;
        private readonly float _constant;

        private F2Value(SgPort port, float constant)
        {
            _port = port;
            _constant = constant;
        }

        public static implicit operator F2Value(SgPort port)
        {
            return new F2Value(port, 0f);
        }

        public static implicit operator F2Value(float constant)
        {
            return new F2Value(null, constant);
        }

        internal SgNode ApplyTo(SgNode node, string input)
        {
            return _port != null ? node.In(input, _port) : node.In(input, _constant);
        }
    }

    /// <summary>Operaciones escalares y vectoriales sobre un grafo en construcción.</summary>
    public sealed class F2GraphOps
    {
        private readonly SgGraph _g;

        public F2GraphOps(SgGraph graph)
        {
            _g = graph;
        }

        private SgPort Binary(string node, F2Value a, F2Value b, string inA = "A", string inB = "B")
        {
            SgNode n = _g.Node(node);
            a.ApplyTo(n, inA);
            b.ApplyTo(n, inB);
            return n.Out();
        }

        private SgPort Unary(string node, F2Value a, string input = "In")
        {
            SgNode n = _g.Node(node);
            a.ApplyTo(n, input);
            return n.Out();
        }

        public SgPort Add(F2Value a, F2Value b) { return Binary("AddNode", a, b); }
        public SgPort Sub(F2Value a, F2Value b) { return Binary("SubtractNode", a, b); }
        public SgPort Mul(F2Value a, F2Value b) { return Binary("MultiplyNode", a, b); }
        public SgPort Div(F2Value a, F2Value b) { return Binary("DivideNode", a, b); }
        public SgPort Pow(F2Value a, F2Value b) { return Binary("PowerNode", a, b); }
        public SgPort Max(F2Value a, F2Value b) { return Binary("MaximumNode", a, b); }
        public SgPort Min(F2Value a, F2Value b) { return Binary("MinimumNode", a, b); }
        public SgPort Mod(F2Value a, F2Value b) { return Binary("ModuloNode", a, b); }

        /// <summary>atan2(y, x): el nodo Arctangent2 de Shader Graph toma A = y y B = x.</summary>
        public SgPort Atan2(F2Value y, F2Value x) { return Binary("Arctangent2Node", y, x); }

        public SgPort Dot(F2Value a, F2Value b) { return Binary("DotProductNode", a, b); }
        public SgPort Distance(F2Value a, F2Value b) { return Binary("DistanceNode", a, b); }

        /// <summary>1 si <paramref name="value"/> &gt;= <paramref name="edge"/>, 0 si no.</summary>
        public SgPort Step(F2Value edge, F2Value value) { return Binary("StepNode", edge, value, "Edge", "In"); }

        public SgPort Abs(F2Value a) { return Unary("AbsoluteNode", a); }
        public SgPort Sin(F2Value a) { return Unary("SineNode", a); }
        public SgPort Cos(F2Value a) { return Unary("CosineNode", a); }
        public SgPort Length(F2Value a) { return Unary("LengthNode", a); }
        public SgPort Saturate(F2Value a) { return Unary("SaturateNode", a); }
        public SgPort Floor(F2Value a) { return Unary("FloorNode", a); }
        public SgPort Fraction(F2Value a) { return Unary("FractionNode", a); }
        public SgPort OneMinus(F2Value a) { return Unary("OneMinusNode", a); }
        public SgPort Negate(F2Value a) { return Unary("NegateNode", a); }
        public SgPort Normalize(F2Value a) { return Unary("NormalizeNode", a); }

        public SgPort Lerp(F2Value a, F2Value b, F2Value t)
        {
            SgNode n = _g.Node("LerpNode");
            a.ApplyTo(n, "A");
            b.ApplyTo(n, "B");
            t.ApplyTo(n, "T");
            return n.Out();
        }

        public SgPort Smoothstep(F2Value edge1, F2Value edge2, F2Value value)
        {
            SgNode n = _g.Node("SmoothstepNode");
            edge1.ApplyTo(n, "Edge1");
            edge2.ApplyTo(n, "Edge2");
            value.ApplyTo(n, "In");
            return n.Out();
        }

        /// <summary>Nodo Split: leer los canales con <c>.Out("R")</c>, <c>.Out("G")</c>...</summary>
        public SgNode Split(SgPort vector)
        {
            return _g.Node("SplitNode").In("In", vector);
        }

        public SgPort Combine2(F2Value x, F2Value y)
        {
            SgNode n = _g.Node("CombineNode");
            x.ApplyTo(n, "R");
            y.ApplyTo(n, "G");
            return n.Out("RG");
        }

        public SgPort Combine3(F2Value x, F2Value y, F2Value z)
        {
            SgNode n = _g.Node("CombineNode");
            x.ApplyTo(n, "R");
            y.ApplyTo(n, "G");
            z.ApplyTo(n, "B");
            return n.Out("RGB");
        }

        /// <summary>Segundos desde el inicio (nodo Time, salida Time).</summary>
        public SgPort Time()
        {
            return _g.Node("TimeNode").Out("Time");
        }

        /// <summary>Barra rectangular: 1 dentro de la caja de centro (cx, cy) y semiejes (hx, hy), 0 fuera.</summary>
        public SgPort Rect(F2Value x, F2Value y, F2Value cx, F2Value cy, F2Value hx, F2Value hy)
        {
            SgPort inX = Step(Abs(Sub(x, cx)), hx);
            SgPort inY = Step(Abs(Sub(y, cy)), hy);
            return Mul(inX, inY);
        }
    }
}
