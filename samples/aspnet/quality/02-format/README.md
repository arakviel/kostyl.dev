# Приклади до лекції про форматування

`apply.sh <папка>` копіює `../start` і накладає файли лекції: `.editorconfig`, `.gitattributes`,
CSharpier у `dotnet-tools.json`, налаштування VS Code і вже відформатований код.

```bash
sh apply.sh ~/tm-format
cd ~/tm-format
dotnet tool restore
dotnet csharpier check .
```
