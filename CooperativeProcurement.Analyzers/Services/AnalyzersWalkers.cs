using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CooperativeProcurement.Analyzers.Services
{
    /// <summary>
    /// Обходчик для поиска методов с атрибутами
    /// </summary>
    public class AttributeWalker : CSharpSyntaxWalker
    {
        public List<(string ClassName, string MethodName, int Line, string AttributeName)> AttributedMethods { get; } = [];
        private string? _currentClassName;
        private readonly string _fileName;

        public AttributeWalker(string fileName)
        {
            this._fileName = fileName;
        }

        public override void VisitClassDeclaration(ClassDeclarationSyntax node)
        {
            this._currentClassName = node.Identifier.Text;
            base.VisitClassDeclaration(node);
        }

        public override void VisitMethodDeclaration(MethodDeclarationSyntax node)
        {
            if (this._currentClassName != null && node.AttributeLists.Any())
            {
                int line = node.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
                foreach (AttributeListSyntax attrList in node.AttributeLists)
                {
                    foreach (AttributeSyntax attr in attrList.Attributes)
                    {
                        AttributedMethods.Add((
                            this._currentClassName,
                            node.Identifier.Text,
                            line,
                            attr.Name.ToString()
                        ));
                    }
                }
            }
            base.VisitMethodDeclaration(node);
        }
    }

    /// <summary>
    /// Счётчик цикломатической сложности метода
    /// </summary>
    public class ComplexityCounter : CSharpSyntaxWalker
    {
        public int Complexity { get; private set; } = 1;

        public override void VisitIfStatement(IfStatementSyntax node)
        {
            Complexity++;
            base.VisitIfStatement(node);
        }

        public override void VisitWhileStatement(WhileStatementSyntax node)
        {
            Complexity++;
            base.VisitWhileStatement(node);
        }

        public override void VisitForStatement(ForStatementSyntax node)
        {
            Complexity++;
            base.VisitForStatement(node);
        }

        public override void VisitForEachStatement(ForEachStatementSyntax node)
        {
            Complexity++;
            base.VisitForEachStatement(node);
        }

        public override void VisitCaseSwitchLabel(CaseSwitchLabelSyntax node)
        {
            Complexity++;
            base.VisitCaseSwitchLabel(node);
        }

        public override void VisitCatchClause(CatchClauseSyntax node)
        {
            Complexity++;
            base.VisitCatchClause(node);
        }

        public override void VisitConditionalExpression(ConditionalExpressionSyntax node)
        {
            Complexity++;
            base.VisitConditionalExpression(node);
        }

        public override void VisitBinaryExpression(BinaryExpressionSyntax node)
        {
            if (node.IsKind(SyntaxKind.LogicalAndExpression) || node.IsKind(SyntaxKind.LogicalOrExpression))
            {
                Complexity++;
            }
            base.VisitBinaryExpression(node);
        }
    }

    /// <summary>
    /// Обходчик для анализа цикломатической сложности всех методов
    /// </summary>
    public class ComplexityWalker : CSharpSyntaxWalker
    {
        public List<(string ClassName, string MethodName, int Complexity, int LineCount)> MethodComplexity { get; } = [];
        private string? _currentClassName;

        public override void VisitClassDeclaration(ClassDeclarationSyntax node)
        {
            this._currentClassName = node.Identifier.Text;
            base.VisitClassDeclaration(node);
        }

        public override void VisitMethodDeclaration(MethodDeclarationSyntax node)
        {
            if (this._currentClassName != null)
            {
                ComplexityCounter counter = new();
                counter.Visit(node);

                FileLinePositionSpan span = node.GetLocation().GetLineSpan();
                int lineCount = span.EndLinePosition.Line - span.StartLinePosition.Line + 1;

                MethodComplexity.Add((
                    this._currentClassName,
                    node.Identifier.Text,
                    counter.Complexity,
                    lineCount
                ));
            }
            base.VisitMethodDeclaration(node);
        }
    }
}
