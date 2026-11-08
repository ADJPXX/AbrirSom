# AbrirSom

Aplicativo Windows simples que abre as configurações de volume por aplicativo do sistema — a tela do Mixer de volume. O projeto não reproduz nem altera o áudio diretamente: ele apenas solicita que o Windows abra essa página.

## Requisitos

- Windows com suporte ao URI `ms-settings:apps-volume`.
- .NET 10 SDK para compilar e executar o projeto.

## Como executar

Na raiz do repositório, execute:

```powershell
dotnet run --project .\AbrirSom\AbrirSom.csproj
```

Para compilar a solução:

```powershell
dotnet build .\AbrirSom.sln
```

## Como funciona

O ponto de entrada está em `AbrirSom/Program.cs`. Ele chama `Process.Start` com o URI `ms-settings:apps-volume` e `UseShellExecute = true`, deixando o Windows encaminhar a solicitação ao aplicativo Configurações. Se o início retornar um processo, o programa chama `WaitForExit` e aguarda seu encerramento.

O projeto é um executável sem console (`WinExe`), não possui interface própria e não usa pacotes externos. O ícone do aplicativo está em `AbrirSom/Resources/sound.ico`.

## Estrutura

```text
AbrirSom.sln
AbrirSom/
├── AbrirSom.csproj
├── Program.cs
└── Resources/
    └── sound.ico
```

## Observações

- A funcionalidade depende do Windows e do registro do URI `ms-settings:`; em outros sistemas, a solicitação não abrirá essa página.
- O código não trata explicitamente falhas ao iniciar o URI. Além disso, `WaitForExit` pode manter o processo do AbrirSom aguardando enquanto o processo retornado estiver em execução.
