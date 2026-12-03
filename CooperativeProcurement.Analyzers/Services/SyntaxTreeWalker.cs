using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CooperativeProcurement.Analyzers.Services
{
    public class SyntaxTreeWalker : CSharpSyntaxWalker
    {
        public int NodeCount { get; private set; }
        public int TokenCount { get; private set; }

        public SyntaxTreeWalker() : base(SyntaxWalkerDepth.Token) { }

        public override void DefaultVisit(SyntaxNode node)
        {
            NodeCount++;
            base.DefaultVisit(node);
        }

        public override void VisitToken(SyntaxToken token)
        {
            TokenCount++;
            base.VisitToken(token);
        }
    }
}
