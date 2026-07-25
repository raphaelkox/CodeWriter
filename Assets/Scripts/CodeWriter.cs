using System.IO;
using System.Collections.Generic;
using UnityEngine;

namespace KXL
{
    public class CodeWriter
    {
        int currentTab;
        bool commentBlock;
        bool braceInNewLine;

        private readonly TextWriter tw;

        public CodeWriter(TextWriter tw, bool braceInNewLine = false)
        {
            this.tw = tw;
            this.braceInNewLine = braceInNewLine;
        }

        public void TabIn()
        {
            currentTab++;
        }

        public void TabOut()
        {
            currentTab--;
            if (currentTab < 0)
            {
                Debug.LogWarning("Trying to tab out from 0");
                currentTab = 0;
            }
        }

        public void WriteLine(string line)
        {
            string finalLine = "";
            for (int i = 0; i < currentTab; i++)
            {
                finalLine += "\t";
            }

            finalLine += line;
            tw.WriteLine($"{finalLine}");
        }

        public void Write(string line)
        {
            string finalLine = "";
            for (int i = 0; i < currentTab; i++)
            {
                finalLine += "\t";
            }

            finalLine += line;
            tw.Write($"{finalLine}");
        }

        public void OpenBrace()
        {
            string finalLine = "";

            if (braceInNewLine)
            {
                finalLine += "\r\n";
                for (int i = 0; i < currentTab; i++)
                {
                    finalLine += "\t";
                }

                finalLine += "{";
                tw.WriteLine(finalLine);
                TabIn();
            }
            else
            {
                finalLine += "{";
                tw.WriteLine(finalLine);
                TabIn();
            }
        }

        public void CloseBrace()
        {
            TabOut();
            string finalLine = "";
            for (int i = 0; i < currentTab; i++)
            {
                finalLine += "\t";
            }

            finalLine += "}\r\n";
            tw.WriteLine(finalLine);
        }

        public void SkipLine()
        {
            tw.WriteLine();
        }

        public void WriteUsing(params string[] namespaces)
        {
            foreach (string ns in namespaces)
            {
                tw.WriteLine($"using {ns};");
            }

            SkipLine();
        }

        public void WriteNameSpaceInline(string nameSpace)
        {
            WriteLine($"namespace {nameSpace};");
        }

        public void WriteNameSpace(string nameSpace)
        {
            Write($"namespace {nameSpace}");
            OpenBrace();
        }

        public void EndNamespace()
        {
            CloseBrace();
        }

        public void WriteEnum(string enumName, params string[] enumValues)
        {
            Write($"public enum {enumName}");
            OpenBrace();

            foreach (string enumValue in enumValues)
            {
                WriteLine($"{enumValue},");
            }

            CloseBrace();
        }

        public void WriteInterfaceHeader(string interfaceName, params string[] extends)
        {
            string finalLine = $"public interface {interfaceName}";

            if(extends.Length > 0)
            {
                List<string> extendsList = new();
                extendsList.AddRange(extends);

                finalLine += $" : {extendsList[0]}";
                extendsList.RemoveAt(0);

                foreach (string extend in extendsList)
                {
                    finalLine += $", {extend}";
                }
            }

            Write(finalLine);
            OpenBrace();
        }

        public void WriteInterfaceFunction(string functionName, string returnType = "void", List<(string type, string name)> parameters = null)
        {
            string finalLine = $"{returnType} {functionName}(";

            if (parameters != null && parameters.Count > 0)
            {
                finalLine += $"{parameters[0].type} {parameters[0].name}";
                parameters.RemoveAt(0);

                foreach ((string type, string name) parameter in parameters)
                {
                    finalLine += $", {parameter.type} {parameter.name}";
                }
            }

            finalLine += ");";
            WriteLine(finalLine);
        }

        public void WriteInterfaceField(string type, string fieldName, bool privateSetter = false)
        {
            string finalLine = $"{type} {fieldName} {{get; ";

            if (privateSetter)
            {
                finalLine += "private ";
            }
            finalLine += "set; }";

            WriteLine(finalLine);
        }

        public void EndInterface()
        {
            CloseBrace();
        }

        public class ClassHeaderBuilder
        {
            protected string name;
            protected bool isStatic;
            protected bool isPartial;
            protected string parentClass;
            protected List<string> interfaces = new();
            protected List<string> generics = new();
            protected List<string> constraints = new();

            public ClassHeaderBuilder(string className)
            {
                name = className;
            }

            public ClassHeaderBuilder AsStatic()
            {
                isStatic = true;
                return this;
            }

            public ClassHeaderBuilder AsPartial()
            {
                isPartial = true;
                return this;
            }

            public ClassHeaderBuilder WithParent(string parentClass)
            {
                this.parentClass = parentClass;
                return this;
            }

            public ClassHeaderBuilder WithInterfaces(params string[] interfaces)
            {
                this.interfaces.AddRange(interfaces);
                return this;
            }

            public ClassHeaderBuilder WithGenerics(params string[] generics)
            {
                this.generics.AddRange(generics);
                return this;
            }

            public ClassHeaderBuilder WithConstrains(params string[] constraints)
            {
                this.constraints.AddRange(constraints);
                return this;
            }

            public string Build()
            {
                string result = "";

                result += "public ";

                if (isStatic) result += "static ";
                if (isPartial) result += "partial ";

                result += $"class {name}";

                if (generics.Count > 0)
                {
                    result += "<";

                    result += $"{generics[0]}";

                    generics.RemoveAt(0);

                    foreach (string generic in generics)
                    {
                        result += $", {generic}";
                    }

                    result += ">";
                }

                bool hasParentClass = !string.IsNullOrEmpty(parentClass);
                if (hasParentClass)
                {
                    result += $" : {parentClass}";
                }

                if (interfaces.Count > 0)
                {
                    if (!hasParentClass)
                    {
                        result += $" : {interfaces[0]}";
                        interfaces.RemoveAt(0);
                    }

                    foreach (string interfaceName in interfaces)
                    {
                        result += $", {interfaceName}";
                    }
                }

                if (constraints.Count > 0)
                {
                    foreach (var constraint in constraints)
                    {
                        result += "\r\n\t";
                        result += $"where {constraint} ";
                    }
                }

                return result;
            }
        }

        public void WriteClassHeader(ClassHeaderBuilder builder)
        {
            Write(builder.Build());
            OpenBrace();
        }
        
        public void EndClass()
        {
            CloseBrace();
        }

        public class FieldBuilder
        {
            protected string fieldType;
            protected string fieldName;
            protected string accessor = "public";
            protected bool initialize;
            protected bool property;
            protected bool readOnly;
            protected bool serialized;
            protected List<string> attributes = new();

            public FieldBuilder(string fieldType, string fieldName)
            {
                this.fieldType = fieldType;
                this.fieldName = fieldName;
            }

            public FieldBuilder AsPrivate()
            {
                accessor = "private";
                return this;
            }

            public FieldBuilder AsProtected()
            {
                accessor = "protected";
                return this;
            }

            public FieldBuilder AsPublic()
            {
                accessor = "public";
                return this;
            }

            public FieldBuilder AsSerialized()
            {
                serialized = true;
                return this;
            }

            public FieldBuilder WithInitialization()
            {
                initialize = true;
                return this;
            }

            public FieldBuilder WithAttributes(params string[] attributes)
            {
                this.attributes.AddRange(attributes);
                return this;
            }

            public FieldBuilder AsAutomaticProperty(bool readOnly)
            {
                property = true;
                this.readOnly = readOnly;
                return this;
            }

            public string Build()
            {
                string finalLine = "";

                if (serialized)
                {
                    finalLine += "[";
                    if (property)
                    {
                        finalLine += "field:";
                    }
                    finalLine += "SerializeField";
                }

                if (attributes.Count > 0)
                {
                    if (!serialized)
                    {
                        finalLine += "[";
                    }
                    else
                    {
                        finalLine += ", ";
                    }

                    finalLine += attributes[0];
                    attributes.RemoveAt(0);

                    foreach (string attribute in attributes)
                    {
                        finalLine += $", {attribute}";
                    }                    
                }

                if(serialized || attributes.Count > 0)
                {
                    finalLine += "] ";
                }

                finalLine += $"{accessor} {fieldType} {fieldName}";

                if (property)
                {
                    finalLine += "{ get; ";

                    if(readOnly)
                    {
                        finalLine += "private ";
                    }
                    finalLine += "set; }";
                }

                if (initialize)
                {
                    finalLine += " = new()";
                }

                if (!property || initialize)
                {
                    finalLine += ";";
                }
                return finalLine;
            }
        }

        public void WriteField(FieldBuilder builder)
        {
            WriteLine(builder.Build());
        }

        public void WritePublicField(string type, string fieldName)
        {
            WriteLine($"public {type} {fieldName};");
        }

        public void WriteProtectedField(string type, string fieldName)
        {
            WriteLine($"protected {type} {fieldName};");
        }

        public class FunctionHeaderBuilder
        {
            protected string name;
            protected bool isStatic;
            protected bool isOverride;
            protected bool isVirtual;
            protected bool isAbstract;
            protected string accessor = "public";
            protected string returnType = "void";
            protected List<string> generics = new();
            protected List<string> constraints = new();
            protected List<(string type, string name)> parameters = new();

            public FunctionHeaderBuilder(string functionName)
            {
                name = functionName;
            }

            public FunctionHeaderBuilder AsOverride()
            {
                isOverride = true;
                isVirtual = false;
                return this;
            }

            public FunctionHeaderBuilder AsVirtual()
            {
                isVirtual = true;
                isOverride = false;
                return this;
            }

            public FunctionHeaderBuilder AsAbstract()
            {
                isAbstract = true;
                return this;
            }

            public FunctionHeaderBuilder AsStatic()
            {
                isStatic = true;
                return this;
            }

            public FunctionHeaderBuilder AsProtected()
            {
                accessor = "protected";
                return this;
            }

            public FunctionHeaderBuilder AsPrivate()
            {
                accessor = "private";
                return this;
            }

            public FunctionHeaderBuilder WithReturnType(string returnType)
            {
                this.returnType = returnType;
                return this;
            }

            public FunctionHeaderBuilder WithParameters(params (string type, string name)[] parameters)
            {
                this.parameters.AddRange(parameters);
                return this;
            }

            public FunctionHeaderBuilder WithGenerics(params string[] generics)
            {
                this.generics.AddRange(generics);
                return this;
            }

            public FunctionHeaderBuilder WithConstrains(params string[] constraints)
            {
                this.constraints.AddRange(constraints);
                return this;
            }

            public string Build()
            {
                string result = "";

                result += $"{accessor} ";

                if (isStatic) result += "static ";
                if (isVirtual) result += "virtual ";
                if (isOverride) result += "override ";
                if (isAbstract) result += "abstract ";

                result += $"{returnType} {name}";

                if (generics.Count > 0)
                {
                    result += "<";

                    result += $"{generics[0]}";

                    generics.RemoveAt(0);

                    foreach (string generic in generics)
                    {
                        result += $", {generic}";
                    }

                    result += ">";
                }

                result += "(";

                if (parameters.Count > 0)
                {
                    result += $"{parameters[0].type} {parameters[0].name}";

                    parameters.RemoveAt(0);

                    foreach (var parameter in parameters)
                    {
                        result += $", {parameter.type} {parameter.name}";
                    }
                }

                result += ")";

                if (constraints.Count > 0)
                {
                    foreach (var constraint in constraints)
                    {
                        result += "\r\n\t";
                        result += $"where {constraint} ";
                    }
                }

                return result;
            }
        }

        public void WriteFunctionHeader(FunctionHeaderBuilder builder, bool noBodyDefinition = false)
        {
            Write(builder.Build());

            if (noBodyDefinition)
            {
                WriteLine(";");
            }
            else
            {
                OpenBrace();
            }
        }

        public void EndFunction()
        {
            CloseBrace();
        }

        public void WriteComment(string comment)
        {
            string finalLine = "";
            if (!commentBlock)
            {
                finalLine += $"// ";
            }
            finalLine += comment;
            WriteLine(finalLine);
        }

        public void StartCommentBlock(string comment)
        {
            WriteLine($"/* {comment}");
            commentBlock = true;
        }

        public void EndCommentBlock(string comment)
        {
            WriteLine($"{comment} */");
            commentBlock = false;
        }
    }
}
