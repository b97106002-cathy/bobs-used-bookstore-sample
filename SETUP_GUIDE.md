# Kiro 開發環境完整設定指南

本文件記錄了在 macOS 上設定 Kiro 開發環境的完整過程，包括解決的所有問題和配置步驟。

## 目錄
1. [MCP 配置問題解決](#mcp-配置問題解決)
2. [Git 配置](#git-配置)
3. [GitHub 整合設定](#github-整合設定)
4. [.NET SDK 安裝](#net-sdk-安裝)
5. [SQL Server 問題解決](#sql-server-問題解決)
6. [常用指令參考](#常用指令參考)

---

## MCP 配置問題解決

### 問題描述
PostgreSQL MCP 服務器無法啟動，錯誤訊息：
```
realpath: command not found
dirname: command not found
/python: No such file or directory
```

### 解決方案
更新 MCP 配置文件，添加完整的 PATH 環境變數：

**檔案位置**: `.kiro/settings/mcp.json`
```json
{
  "mcpServers": {
    "postgres": {
      "command": "uvx",
      "args": [
        "awslabs.postgres-mcp-server@latest"
      ],
      "env": {
        "FASTMCP_LOG_LEVEL": "ERROR",
        "PATH": "/opt/homebrew/opt/coreutils/libexec/gnubin:/opt/homebrew/bin:/usr/bin:/bin:/usr/sbin:/sbin:/usr/local/bin"
      },
      "disabled": false,
      "autoApprove": []
    }
  }
}
```

### 原因
macOS 上的 Unix 工具（如 `realpath` 和 `dirname`）位於 Homebrew 安裝的 coreutils 包中，需要在 PATH 中包含正確的路徑。

---

## Git 配置

### 問題描述
Kiro 無法找到 Git 執行檔。

### 解決方案

1. **檢查 Git 安裝**:
```bash
which git
# 輸出: /usr/bin/git
```

2. **創建 Kiro Git 配置**:

**工作區級別** (`.kiro/settings/settings.json`):
```json
{
  "git.path": "/usr/bin/git"
}
```

**用戶級別** (`~/.kiro/settings/cli.json`):
```json
{
  "git.path": "/usr/bin/git",
  "mcp.loadedBefore": true
}
```

---

## GitHub 整合設定

### 設定步驟

1. **初始化 Git 儲存庫**:
```bash
git init
git add .
git commit -m "Initial commit: Project setup with specs and configuration"
```

2. **連接 GitHub 儲存庫**:
```bash
git remote add origin https://github.com/b97106002-cathy/bobs-used-bookstore-sample.git
```

3. **處理合併衝突**:
```bash
git pull origin main --allow-unrelated-histories
# 解決 README.md 和 .gitignore 的衝突
git add README.md .gitignore
git commit -m "Merge remote repository with local changes"
```

4. **推送到 GitHub**:
```bash
git push origin main
```

### 常用 GitHub 指令

```bash
# 基本操作
git status                    # 檢查狀態
git add .                     # 添加所有檔案
git commit -m "訊息"          # 提交變更
git push origin main          # 推送到主分支
git pull origin main          # 拉取最新變更

# 分支操作
git branch                    # 查看分支
git checkout -b feature/name  # 創建並切換分支
git merge feature/name        # 合併分支

# 查看歷史
git log --oneline            # 簡潔歷史
git log --graph              # 圖形化歷史
```

---

## .NET SDK 安裝

### 問題描述
系統沒有安裝 .NET SDK，無法建置 .NET 專案。

### 解決方案

1. **安裝 .NET 10 SDK** (使用 Homebrew):
```bash
brew install --cask dotnet-sdk
```

2. **安裝 .NET 6.0 SDK** (專案需要):
```bash
curl -sSL https://dot.net/v1/dotnet-install.sh | bash /dev/stdin --version 6.0.428
```

3. **設定環境變數**:
```bash
# 添加到 ~/.zshrc
export PATH="$HOME/.dotnet:$PATH"
export PATH="$PATH:/Users/laicathy/.dotnet/tools"
```

4. **安裝 Entity Framework 工具**:
```bash
dotnet tool install --global dotnet-ef --version 6.0.36
```

5. **驗證安裝**:
```bash
dotnet --version          # 應顯示 6.0.428
dotnet --list-sdks        # 列出所有 SDK
```

### 常用 .NET 指令

```bash
# 建置和執行
dotnet build              # 建置專案
dotnet run               # 執行專案
dotnet test              # 執行測試
dotnet clean             # 清理建置輸出

# Entity Framework
dotnet ef migrations add InitialCreate    # 創建遷移
dotnet ef database update               # 更新資料庫
dotnet ef migrations remove             # 移除遷移
```

---

## SQL Server 問題解決

### 問題描述
專案配置為使用 SQL Server LocalDB，但 LocalDB 在 macOS 上不可用。

### 解決方案：改用 SQLite

#### 1. 更新連接字串

**appsettings.Development.json**:
```json
{  
  "ConnectionStrings": {
    "BookstoreDbDefaultConnection": "Data Source=bookstore.db"
  }
}
```

**appsettings.Test.json**:
```json
{
  "ConnectionStrings": {
    "BookstoreDbDefaultConnection": "Data Source=bookstore.db"
  }
}
```

#### 2. 修改 DbContext 配置

**app/Bookstore.Web/Startup/ServicesSetup.cs**:
```csharp
var connString = GetDatabaseConnectionString(builder.Configuration);

// 檢查是否為 SQLite 連接字串
if (connString.Contains("Data Source=") && connString.EndsWith(".db"))
{
    builder.Services.AddDbContext<ApplicationDbContext>(option => option.UseSqlite(connString));
}
else
{
    builder.Services.AddDbContext<ApplicationDbContext>(option => option.UseSqlServer(connString));
}
```

#### 3. 更新 SQLite 套件版本

**app/Bookstore.Web/Bookstore.Web.csproj**:
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="6.0.36" />
```

#### 4. 修改 ApplicationDbContext 處理 RowVersion

**app/Bookstore.Data/ApplicationDbContext.cs**:
```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // SQLite 不支援 SQL Server 的 Timestamp，所以我們需要特殊處理
    if (Database.ProviderName == "Microsoft.EntityFrameworkCore.Sqlite")
    {
        // 為所有繼承 Entity 的類型配置 RowVersion 為可選
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var rowVersionProperty = entityType.FindProperty("RowVersion");
            if (rowVersionProperty != null)
            {
                rowVersionProperty.IsNullable = true;
                rowVersionProperty.SetDefaultValue(new byte[0]);
            }
        }
    }
    
    // ... 其他配置
}
```

#### 5. 創建和應用遷移

```bash
# 在 app/Bookstore.Data 目錄中
dotnet ef migrations add InitialCreate --startup-project ../Bookstore.Web
dotnet ef database update --startup-project ../Bookstore.Web
```

### 結果
- ✅ 應用程式成功啟動
- ✅ 資料庫連接正常
- ✅ 監聽端口: 
  - HTTPS: https://localhost:5000
  - HTTP: http://localhost:5001

---

## 常用指令參考

### 專案執行

```bash
# 從專案根目錄執行
export PATH="$HOME/.dotnet:$PATH:/Users/laicathy/.dotnet/tools"
cd app/Bookstore.Web
dotnet run

# 或者從根目錄執行
dotnet run --project app/Bookstore.Web
```

### 資料庫操作

```bash
# 創建遷移
cd app/Bookstore.Data
dotnet ef migrations add MigrationName --startup-project ../Bookstore.Web

# 更新資料庫
dotnet ef database update --startup-project ../Bookstore.Web

# 移除最後一個遷移
dotnet ef migrations remove --startup-project ../Bookstore.Web
```

### Git 工作流程

```bash
# 日常開發流程
git status                    # 檢查狀態
git add .                     # 暫存變更
git commit -m "描述變更"       # 提交變更
git push origin main          # 推送到遠端

# 分支開發流程
git checkout -b feature/new-feature  # 創建功能分支
# ... 開發 ...
git add .
git commit -m "Add new feature"
git push origin feature/new-feature
# 在 GitHub 上創建 Pull Request
```

---

## 故障排除

### 常見問題

1. **dotnet 指令找不到**:
   ```bash
   export PATH="$HOME/.dotnet:$PATH"
   ```

2. **Entity Framework 工具找不到**:
   ```bash
   export PATH="$PATH:/Users/laicathy/.dotnet/tools"
   ```

3. **資料庫連接失敗**:
   - 檢查連接字串格式
   - 確認資料庫檔案權限
   - 重新執行遷移

4. **MCP 服務器啟動失敗**:
   - 檢查 PATH 環境變數
   - 確認 uvx 和 uv 已安裝
   - 重新啟動 Kiro

### 環境變數設定

將以下內容添加到 `~/.zshrc`:
```bash
# .NET Core SDK
export PATH="$HOME/.dotnet:$PATH"
export PATH="$PATH:/Users/laicathy/.dotnet/tools"

# Homebrew
export PATH="/opt/homebrew/bin:$PATH"
```

---

## 總結

通過以上設定，我們成功解決了：

1. ✅ MCP PostgreSQL 服務器連接問題
2. ✅ Git 配置和 GitHub 整合
3. ✅ .NET SDK 安裝和配置
4. ✅ SQL Server LocalDB 替換為 SQLite
5. ✅ Entity Framework 遷移和資料庫初始化

現在你的 Kiro 開發環境已經完全配置好，可以正常開發 .NET 應用程式了！

---

**最後更新**: 2026年1月5日  
**適用系統**: macOS (Apple Silicon)  
**測試專案**: Bob's Used Books Sample Application