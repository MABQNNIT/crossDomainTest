namespace Star.CrossDomainTest.ClientApiGenerator;

public class ClientApiFacadeGenerator
{
    private readonly Indentation _indentation;

    public ClientApiFacadeGenerator()
    {
        _indentation = new Indentation("\t");
    }

    public async Task<string?> Generate(ClientApiClassInfo clientApiClassInfo)
    {
        _indentation.Reset();

        var builder = new IndentationStringBuilder(_indentation);

        GenerateUsings(clientApiClassInfo, builder);
        GenerateNamespace(clientApiClassInfo, builder);
        GenerateClass(clientApiClassInfo, builder);

        return await Task.FromResult(builder.ToString());
    }

    private IndentationStringBuilder GenerateClass(ClientApiClassInfo clientApiClassInfo, IndentationStringBuilder builder)
    {
        builder.AppendLine($"public class {clientApiClassInfo.Name}");
        builder.AppendLine("{");

        _indentation.Increase();
        CreateMethods(clientApiClassInfo.Methods, builder);
        _indentation.Decrease();

        builder.AppendLine("}");

        return builder;
    }

    private IndentationStringBuilder CreateMethods(IEnumerable<ClientApiMethodInfo> clientApiMethodInfos,
        IndentationStringBuilder builder)
    {
        foreach (var clientApiMethodInfo in clientApiMethodInfos)
        {
            CreateMethod(clientApiMethodInfo, builder);
        }

        return builder;
    }

    private IndentationStringBuilder CreateMethod(ClientApiMethodInfo clientApiMethodInfo,
        IndentationStringBuilder builder)
    {
        builder.AppendLine($"{clientApiMethodInfo.Visibility}{clientApiMethodInfo.Async}{clientApiMethodInfo.ReturnType}{clientApiMethodInfo.Name}()");
        builder.AppendLine("{");
        _indentation.Increase();
        builder.AppendLine("// method body");
        builder.AppendLine("// method body");
        _indentation.Decrease();
        builder.AppendLine("}");
        builder.AppendLine();

        return builder;
    }

    private void GenerateNamespace(ClientApiClassInfo clientApiClassInfo, IndentationStringBuilder builder)
    {
        builder.AppendLine($"namespace {clientApiClassInfo.NameSpace};");
        builder.AppendLine();
    }

    private void GenerateUsings(ClientApiClassInfo clientApiClassInfo, IndentationStringBuilder builder)
    {
        builder.AppendLine("using System;");
        builder.AppendLine();
    }
}