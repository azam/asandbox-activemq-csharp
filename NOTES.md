## NOTES

Notes on creating a multi module solution

```sh
dotnet new sln -o SandboxActiveMQ
dotnet new classlib -o SandboxActiveMQ.Common
dotnet new web -o SandboxActiveMQ.SubsystemA
dotnet new web -o SandboxActiveMQ.SubsystemB
dotnet new mstest -o SandboxActiveMQ.Test
dotnet sln SandboxActiveMQ/SandboxActiveMQ.sln add SandboxActiveMQ.Common/SandboxActiveMQ.Common.csproj SandboxActiveMQ.SubsystemA/SandboxActiveMQ.SubsystemA.csproj SandboxActiveMQ.SubsystemB/SandboxActiveMQ.SubsystemB.csproj SandboxActiveMQ.Test/SandboxActiveMQ.Test.csproj
dotnet add SandboxActiveMQ.SubsystemA/SandboxActiveMQ.SubsystemA.csproj reference SandboxActiveMQ.Common/SandboxActiveMQ.Common.csproj
dotnet add SandboxActiveMQ.SubsystemB/SandboxActiveMQ.SubsystemB.csproj reference SandboxActiveMQ.Common/SandboxActiveMQ.Common.csproj
dotnet add SandboxActiveMQ.Test/SandboxActiveMQ.Test.csproj reference SandboxActiveMQ.Common/SandboxActiveMQ.Common.csproj  SandboxActiveMQ.SubsystemA/SandboxActiveMQ.SubsystemA.csproj  SandboxActiveMQ.SubsystemB/SandboxActiveMQ.SubsystemB.csproj
dotnet add package MassTransit.ActiveMQ --version 8.5.2 --project SandboxActiveMQ.Common
dotnet add package DotNetEnv --version 3.1.1 --project SandboxActiveMQ.Common
```
