using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;

namespace CooperativeProcurement.Analyzers.Analyzers
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public class MethodCommentAnalyzer : DiagnosticAnalyzer
    {
        public static AnalysisMode Mode { get; set; } = AnalysisMode.Syntactic;

        private const string DiagnosticId = "CP001";
        private const string Category = "Documentation";

        private static readonly DiagnosticDescriptor Rule = new(
            id: DiagnosticId,
            title: "Публичные методы должны иметь XML-комментарии",
            messageFormat: "Публичный метод '{0}' не содержит XML-комментарий (/// <summary>...)",
            category: Category,
            defaultSeverity: DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description: "Все публичные методы должны быть задокументированы с помощью XML-комментариев для улучшения читаемости и поддержки кода."
        );

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics
            => ImmutableArray.Create(Rule);

        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();

            context.RegisterSyntaxNodeAction(AnalyzeMethod, SyntaxKind.MethodDeclaration);
        }

        private void AnalyzeMethod(SyntaxNodeAnalysisContext context)
        {
            switch (Mode)
            {
                case AnalysisMode.Syntactic:
                    AnalyzeMethodSyntactic(context);
                    break;
                case AnalysisMode.Semantic:
                    AnalyzeMethodSemantic(context);
                    break;
                default:
                    AnalyzeMethodSyntactic(context);
                    break;
            }
        }

        /// <summary>
        /// Анализ метода на наличие комментария (синтаксический подход через тривии)
        /// </summary>
        private void AnalyzeMethodSyntactic(SyntaxNodeAnalysisContext context)
        {
            MethodDeclarationSyntax methodDeclaration = (MethodDeclarationSyntax)context.Node;

            bool isPublic = methodDeclaration.Modifiers.Any(SyntaxKind.PublicKeyword);
            bool isProtected = methodDeclaration.Modifiers.Any(SyntaxKind.ProtectedKeyword);
            bool isInternal = methodDeclaration.Modifiers.Any(SyntaxKind.InternalKeyword);

            if (!isPublic && !isProtected && !isInternal)
            {
                return;
            }

            if (methodDeclaration.Modifiers.Any(SyntaxKind.OverrideKeyword))
            {
                return;
            }

            bool hasComment = HasXmlComment(methodDeclaration);

            if (!hasComment)
            {
                Diagnostic diagnostic = Diagnostic.Create(
                    Rule,
                    methodDeclaration.Identifier.GetLocation(),
                    methodDeclaration.Identifier.Text
                );

                context.ReportDiagnostic(diagnostic);
            }
        }

        /// <summary>
        /// Проверка наличия XML-комментария перед методом
        /// </summary>
        private bool HasXmlComment(MethodDeclarationSyntax method)
        {
            SyntaxTriviaList leadingTrivia = method.GetLeadingTrivia();

            foreach (SyntaxTrivia trivia in leadingTrivia)
            {
                if (trivia.Kind() is SyntaxKind.SingleLineDocumentationCommentTrivia or
                    SyntaxKind.MultiLineDocumentationCommentTrivia)
                {
                    SyntaxNode? structure = trivia.GetStructure();
                    if (structure != null)
                    {
                        if (structure is DocumentationCommentTriviaSyntax documentation)
                        {
                            bool hasSummary = documentation.Content
                                .OfType<XmlElementSyntax>()
                                .Any(e => e.StartTag.Name.ToString() == "summary");

                            if (hasSummary)
                            {
                                return true;
                            }
                        }
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Анализ с использованием SemanticModel (семантический подход)
        /// </summary>
        private void AnalyzeMethodSemantic(SyntaxNodeAnalysisContext context)
        {
            MethodDeclarationSyntax methodDeclaration = (MethodDeclarationSyntax)context.Node;
            SemanticModel semanticModel = context.SemanticModel;

            IMethodSymbol? methodSymbol = semanticModel.GetDeclaredSymbol(methodDeclaration);
            if (methodSymbol == null)
            {
                return;
            }

            if (methodSymbol.DeclaredAccessibility == Accessibility.Private)
            {
                return;
            }

            if (methodSymbol.IsOverride)
            {
                return;
            }

            string? documentation = methodSymbol.GetDocumentationCommentXml();
            if (string.IsNullOrEmpty(documentation))
            {
                Diagnostic diagnostic = Diagnostic.Create(
                    Rule,
                    methodDeclaration.Identifier.GetLocation(),
                    methodDeclaration.Identifier.Text
                );
                context.ReportDiagnostic(diagnostic);
            }
        }
    }
}
