using CooperativeProcurement.Analyzers.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CooperativeProcurement.Analyzers.Services
{
    /// <summary>
    /// Обходчик для сбора информации о всех классах
    /// </summary>
    public class AllClassesWalker : CSharpSyntaxWalker
    {
        public List<ClassInfo> Classes { get; } = [];
        private readonly string _projectName;
        private readonly string _fileName;
        private readonly string _filePath;
        private string? _currentNamespace;

        public AllClassesWalker(string projectName, string fileName, string filePath)
        {
            this._projectName = projectName;
            this._fileName = fileName;
            this._filePath = filePath;
        }

        public override void VisitNamespaceDeclaration(NamespaceDeclarationSyntax node)
        {
            this._currentNamespace = node.Name.ToString();
            base.VisitNamespaceDeclaration(node);
        }

        public override void VisitFileScopedNamespaceDeclaration(FileScopedNamespaceDeclarationSyntax node)
        {
            this._currentNamespace = node.Name.ToString();
            base.VisitFileScopedNamespaceDeclaration(node);
        }

        public override void VisitClassDeclaration(ClassDeclarationSyntax node)
        {
            ClassInfo classInfo = new()
            {
                Name = node.Identifier.Text,
                FullName = string.IsNullOrEmpty(this._currentNamespace)
                    ? node.Identifier.Text
                    : $"{this._currentNamespace}.{node.Identifier.Text}",
                Namespace = this._currentNamespace ?? "global",
                Modifiers = node.Modifiers.Select(m => m.Text).ToList(),
                BaseType = node.BaseList?.Types.FirstOrDefault()?.ToString() ?? "object",
                Interfaces = node.BaseList?.Types.Skip(1).Select(t => t.ToString()).ToList() ?? [],
                Line = node.GetLocation().GetLineSpan().StartLinePosition.Line + 1,
                ProjectName = this._projectName,
                FilePath = this._filePath
            };

            // Методы
            foreach (MethodDeclarationSyntax member in node.Members.OfType<MethodDeclarationSyntax>())
            {
                MethodInfo methodInfo = ExtractMethodInfo(member);
                classInfo.Methods.Add(methodInfo);
            }

            // Свойства
            foreach (PropertyDeclarationSyntax member in node.Members.OfType<PropertyDeclarationSyntax>())
            {
                PropertyInfo propInfo = ExtractPropertyInfo(member);
                classInfo.Properties.Add(propInfo);
            }

            // Поля
            foreach (FieldDeclarationSyntax member in node.Members.OfType<FieldDeclarationSyntax>())
            {
                foreach (VariableDeclaratorSyntax variable in member.Declaration.Variables)
                {
                    FieldInfo fieldInfo = new()
                    {
                        Name = variable.Identifier.Text,
                        Type = member.Declaration.Type.ToString(),
                        Modifiers = member.Modifiers.Select(m => m.Text).ToList(),
                        Line = member.GetLocation().GetLineSpan().StartLinePosition.Line + 1
                    };
                    classInfo.Fields.Add(fieldInfo);
                }
            }

            Classes.Add(classInfo);
            base.VisitClassDeclaration(node);
        }

        private MethodInfo ExtractMethodInfo(MethodDeclarationSyntax node)
        {
            MethodInfo info = new()
            {
                Name = node.Identifier.Text,
                ReturnType = node.ReturnType.ToString(),
                Modifiers = node.Modifiers.Select(m => m.Text).ToList(),
                Line = node.GetLocation().GetLineSpan().StartLinePosition.Line + 1,
                HasBody = node.Body != null,
                IsAsync = node.Modifiers.Any(m => m.Text == "async"),
                IsStatic = node.Modifiers.Any(m => m.Text == "static"),
                IsPublic = node.Modifiers.Any(m => m.Text == "public"),
                Attributes = node.AttributeLists
                    .SelectMany(al => al.Attributes)
                    .Select(a => a.Name.ToString())
                    .ToList()
            };

            // Параметры
            foreach (ParameterSyntax param in node.ParameterList.Parameters)
            {
                ParameterInfo paramInfo = new()
                {
                    Name = param.Identifier.Text,
                    Type = param.Type?.ToString() ?? "var",
                    HasDefaultValue = param.Default != null
                };
                if (param.Default != null)
                {
                    paramInfo.DefaultValue = param.Default.Value.ToString();
                }
                info.Parameters.Add(paramInfo);
            }

            // Количество строк
            if (node.Body != null)
            {
                int lines = node.Body.Statements.Count;
                info.LineCount = lines;
            }

            // Цикломатическая сложность
            ComplexityCounter complexityWalker = new();
            complexityWalker.Visit(node);
            info.ComplexityScore = complexityWalker.Complexity;

            return info;
        }

        private PropertyInfo ExtractPropertyInfo(PropertyDeclarationSyntax node)
        {
            PropertyInfo info = new()
            {
                Name = node.Identifier.Text,
                Type = node.Type.ToString(),
                Modifiers = node.Modifiers.Select(m => m.Text).ToList(),
                Line = node.GetLocation().GetLineSpan().StartLinePosition.Line + 1,
                HasGetter = node.AccessorList?.Accessors.Any(a => a.Kind() == SyntaxKind.GetAccessorDeclaration) ?? false,
                HasSetter = node.AccessorList?.Accessors.Any(a => a.Kind() == SyntaxKind.SetAccessorDeclaration) ?? false,
                IsAutoProperty = node.AccessorList?.Accessors.Any(a => a.Body == null && a.ExpressionBody == null) ?? false
            };
            return info;
        }
    }
}
