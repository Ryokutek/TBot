$ErrorActionPreference = 'Stop'

$output = Join-Path $PSScriptRoot 'nuget-local'
$projects = @(
    'src/TBot.Dto/TBot.Dto.csproj',
    'src/TBot.Core/TBot.Core.csproj',
    'src/TBot.Client/TBot.Client.csproj',
    'src/TBot.Client.Asp.Extensions/TBot.Client.Asp.Extensions.csproj'
)

foreach ($project in $projects) {
    dotnet pack (Join-Path $PSScriptRoot $project) --configuration Release --output $output
    if ($LASTEXITCODE -ne 0) {
        throw "Pack failed: $project"
    }
}
