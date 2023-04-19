namespace Star.CrossDomainTest.ClientApiGenerator;

public class ClientApiFacadeGenerator
{

    public async Task<string?> Generate(ClientApiClassInfo clientApiClassInfo)
    {
        var indentation = new Indentation("\t");
        indentation.Reset();

        var builder = new IndentationStringBuilder(indentation);

        GenerateUsings(clientApiClassInfo, builder);
        GenerateNamespace(clientApiClassInfo, builder);
        GenerateClass(clientApiClassInfo, builder);

        return await Task.FromResult(builder.ToString());
    }

    private IndentationStringBuilder GenerateClass(ClientApiClassInfo clientApiClassInfo, IndentationStringBuilder builder)
    {
        builder.AppendLine($"public class {clientApiClassInfo.Name}");
        builder.AppendLine("{");

        builder.Indentation.Increase();
        CreateMethods(clientApiClassInfo.Methods, builder);
        builder.Indentation.Decrease();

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
        builder.Indentation.Increase();
        builder.AppendLine("// method body");
        builder.AppendLine("// method body");
        builder.Indentation.Decrease();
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