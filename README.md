# GitHub CI/CD 整合專案

這個專案展示如何在 Kiro 中整合 GitHub CI/CD 流程。

## CI/CD 流程說明

### 自動化流程
- **推送到 `main` 分支**: 觸發完整的 CI/CD 流程
- **推送到 `develop` 分支**: 只執行測試
- **Pull Request**: 執行測試和程式碼檢查

### 工作流程階段

1. **測試階段 (Test)**
   - 恢復 NuGet 套件
   - 建置專案
   - 執行單元測試
   - 產生程式碼覆蓋率報告

2. **建置和推送階段 (Build & Push)**
   - 建置 Docker 映像檔
   - 推送到 GitHub Container Registry

3. **部署階段 (Deploy)**
   - 部署到 AWS ECS
   - 更新服務

## 設定步驟

### 1. GitHub Secrets 設定
在 GitHub 倉庫的 Settings > Secrets and variables > Actions 中添加：

```
AWS_ACCESS_KEY_ID=your-aws-access-key
AWS_SECRET_ACCESS_KEY=your-aws-secret-key
```

### 2. 本地開發流程

```bash
# 創建功能分支
git checkout -b feature/new-feature

# 開發完成後
git add .
git commit -m "Add new feature"
git push origin feature/new-feature

# 創建 Pull Request 進行程式碼審查
# 合併後自動部署到生產環境
```

### 3. 監控和除錯

- 在 GitHub Actions 頁面查看工作流程執行狀態
- 檢查建置日誌和錯誤訊息
- 使用 AWS CloudWatch 監控部署狀態

## 檔案結構

```
.github/
  workflows/
    ci-cd.yml              # 基本 CI/CD 工作流程
    advanced-ci-cd.yml     # 進階 CI/CD 工作流程
Dockerfile                 # Docker 容器設定
.gitignore                # Git 忽略檔案
README.md                 # 專案說明
```

## 最佳實務

- 使用分支保護規則
- 要求 Pull Request 審查
- 自動化測試覆蓋率檢查
- 使用環境變數管理敏感資訊
- 實施漸進式部署策略
