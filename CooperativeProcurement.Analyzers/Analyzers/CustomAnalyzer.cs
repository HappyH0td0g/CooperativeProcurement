using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;

namespace CooperativeProcurement.Analyzers.Analyzers
{
    /// <summary>
    /// Шаблон собственного анализатора.
    /// </summary>
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public class CustomAnalyzer : DiagnosticAnalyzer
    {
        private const string DiagnosticId = "CP0003";
        private const string Category = "CustomRules";

        private static readonly DiagnosticDescriptor Rule = new(
            id: DiagnosticId,
            title: "Заголовок правила",
            messageFormat: "Сообщение для '{0}'",
            category: Category,
            defaultSeverity: DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description: "Описание правила."
        );

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics
            => ImmutableArray.Create(Rule);

        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();

            // Раскомментируйте нужный тип регистрации:
            // context.RegisterSyntaxNodeAction(AnalyzeNode, SyntaxKind.MethodDeclaration);
            // context.RegisterSymbolAction(AnalyzeSymbol, SymbolKind.NamedType);
            // context.RegisterCompilationStartAction(AnalyzeCompilation);
        }

        private void AnalyzeNode(SyntaxNodeAnalysisContext context)
        {
            SyntaxNode node = context.Node;
            _ = context.SemanticModel;

            if (node is MethodDeclarationSyntax method)
            {
                string name = method.Identifier.Text;
                if (!string.IsNullOrEmpty(name) && !char.IsUpper(name[0]))
                {
                    Diagnostic diagnostic = Diagnostic.Create(
                        Rule,
                        method.Identifier.GetLocation(),
                        name
                    );
                    context.ReportDiagnostic(diagnostic);
                }
            }
        }

        private void AnalyzeSymbol(SymbolAnalysisContext context)
        {
            ISymbol symbol = context.Symbol;

            if (symbol is INamedTypeSymbol namedType && namedType.TypeKind == TypeKind.Interface)
            {
                if (!namedType.Name.StartsWith("I"))
                {
                    Diagnostic diagnostic = Diagnostic.Create(
                        Rule,
                        namedType.Locations.FirstOrDefault(),
                        namedType.Name
                    );
                    context.ReportDiagnostic(diagnostic);
                }
            }
        }

        private void AnalyzeCompilation(CompilationStartAnalysisContext context)
        {
            // Дополнительные действия при старте компиляции
        }
    }
}
