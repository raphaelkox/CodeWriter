# CodeWriter

Small utility to wrap TextWritter for code generation purposes.
Usually when dealing with Unity InputSystem, I like to wrap it using my own event workflow and manager to handle input recording, and other features and that results in some repetitive coding for each input, so I created this to automate the process, reading from the InputControl asset itself.
It also keep track of indentation to follow the usual c# style so no need to clean up after the generation and also uses the builder pattern for complex declarations of class headers and functions.

Before making it public I made sure to add just one extra feature: support for both styles of braces (new line, on same line), that can be passed as a paramater to the constructor.

## Instructions
Just drop the file inside your project and you're good to go.
Create a new CodeWriter instance and pass a TextWriter open to your file
```
FileInfo fi;
string managerOutputFilePath = $"{outputFolderPath}/{outputFileName}";
fi = new FileInfo(managerOutputFilePath);

using (TextWriter tw = new StreamWriter(fi.Open(FileMode.Create)))
{
    CodeWriter cw = new CodeWriter(tw); // pass true as a second argument for braces in new line
    (...)
}
```

Now you can start using the wrapper.

### Write(string line)
Write the text respecting the current indentation without moving to the next line

### WriteLine(string line)
Write the text respecting the current indentation moving to the next line

### TabIn()/TabOut()
Manually increase/decrease indentation;

### OpenBrace()/CloseBrace()
Open/Close brace blocks respecting the style chosen;

### SkipLine()
Write a blank line

### WriteUsing(params string[] namespaces)
Write a list of using declarations, skipping a line at the end;

### StartNamespace(string namespace)
Start a namespace block with the provided name and opening brace;

### EndNamespace()
End namespace block;

### WriteNamespaceInline(string namespace)
For those using c# 10 write the file scope namespace declaration (no braces);

### WriteEnum(string enumName, params string[] enumValues)
Write an enum declaration with the provided values

### StartInterface(string interfaceName, params string[] extends)
Start an interface declaration, implementing the extends list of interfaces if provided;

### EndInterface()
End interface declaration;

### WriteInterfaceFunction(string functionName, string returnType = "void", List<(string type, string name)> parameters = null)
Write bodyless interface function declaration. Parameters are provided in a (string,string) tuple for type and name

### WriteInterfaceField(string type, string fieldName, bool privateSetter = false)
Write interface property declaration

### ClassHeaderBuilder
Use this to create a new class declaration. Pass the class name to the constructor,
and then use the public methods to set it's parameters.
```
ClassHeaderBuilder newClass = new ClassHeaderBuilder("Foo");
newClass.WithParent("Bar");

// functions can be chained too
newClass.AsPartial().WithInterfaces("IDisposable", "IEnumerable");
```

### StartClass(ClassHeaderBuilder builder)
Start a class declaration using the settings from the builder;

### EndClass()
End class declaration

### FieldBuilder
Builder for field declarations

### WriteField(FieldBuilder builder)
Write field declaration using builder settings;

### WritePublicField(string type, string fieldName)
Simple function to write public fields without attributes

### WriteProtectedField(string type, string fieldName)
Simple function to write protected fields without attributes

### FunctionHeaderBuilder
Builder for function declarations

### StartFunction(FunctionHeaderBuilder builder)
Write field declaration using builder settings;

### EndFunction()
End function declaration

### WriteComment(string comment)
Write single line comment

### StartCommentBlock(string comment)
Write comment starting a multi-line comment block

### EndCommentBlock(string comment)
Write comment ending a multi-line comment block
