# 設計文件

## 概述

DPS 資料庫遷移系統是一個全面的解決方案，用於將 .NET 應用程式從 SQL Server 遷移到 PostgreSQL。系統採用模組化架構，包含結構轉換、資料遷移、代碼更新和驗證等核心組件，確保遷移過程的安全性、完整性和效率。

## 架構

### 系統架構圖

```mermaid
graph TB
    subgraph "遷移控制層"
        MC[Migration Controller]
        CM[Configuration Manager]
        LM[Log Manager]
    end
    
    subgraph "分析層"
        AR[Assessment Report Analyzer]
        DDL[DDL Script Parser]
        CA[Code Analyzer]
    end
    
    subgraph "轉換層"
        SC[Schema Converter]
        QC[Query Converter]
        CC[Code Converter]
    end
    
    subgraph "遷移執行層"
        DM[Data Migrator]
        IM[Index Manager]
        PM[Procedure Migrator]
    end
    
    subgraph "驗證層"
        DV[Data Validator]
        FV[Function Validator]
        PV[Performance Validator]
    end
    
    subgraph "資料庫層"
        SS[(SQL Server)]
        PG[(PostgreSQL)]
    end
    
    MC --> AR
    MC --> SC
    MC --> DM
    MC --> DV
    
    AR --> DDL
    AR --> CA
    
    SC --> QC
    SC --> CC
    
    DM --> IM
    DM --> PM
    
    SS --> AR
    SS --> DM
    PG --> DM
    PG --> DV
    
    CM --> MC
    LM --> MC
```

### 架構原則

1. **分層架構**: 採用清晰的分層設計，每層負責特定功能
2. **模組化**: 各組件獨立開發和測試，支援靈活組合
3. **可擴展性**: 支援插件式架構，便於添加新的轉換規則
4. **容錯性**: 內建錯誤處理和回滾機制
5. **可觀測性**: 全面的日誌記錄和進度追蹤

## 組件和介面

### 1. Migration Controller (遷移控制器)

**職責**: 協調整個遷移流程，管理各組件的執行順序

```csharp
public interface IMigrationController
{
    Task<MigrationResult> ExecuteMigrationAsync(MigrationConfig config);
    Task<bool> ValidatePreconditionsAsync(MigrationConfig config);
    Task<MigrationStatus> GetMigrationStatusAsync(string migrationId);
    Task<bool> RollbackMigrationAsync(string migrationId);
}

public class MigrationConfig
{
    public string SourceConnectionString { get; set; }
    public string TargetConnectionString { get; set; }
    public List<string> TablesToMigrate { get; set; }
    public MigrationOptions Options { get; set; }
    public string AssessmentReportPath { get; set; }
    public string DDLScriptPath { get; set; }
}

public class MigrationResult
{
    public string MigrationId { get; set; }
    public MigrationStatus Status { get; set; }
    public List<MigrationStep> CompletedSteps { get; set; }
    public List<MigrationError> Errors { get; set; }
    public TimeSpan Duration { get; set; }
}
```

### 2. Assessment Report Analyzer (評估報告分析器)

**職責**: 分析 AWS DMS 評估報告，識別遷移複雜度和風險

```csharp
public interface IAssessmentReportAnalyzer
{
    Task<AssessmentResult> AnalyzeReportAsync(string reportPath);
    Task<List<MigrationRisk>> IdentifyRisksAsync(AssessmentResult result);
    Task<MigrationComplexity> CalculateComplexityAsync(AssessmentResult result);
}

public class AssessmentResult
{
    public List<TableInfo> Tables { get; set; }
    public List<ProcedureInfo> Procedures { get; set; }
    public List<FunctionInfo> Functions { get; set; }
    public List<IndexInfo> Indexes { get; set; }
    public List<ConstraintInfo> Constraints { get; set; }
}

public class MigrationRisk
{
    public RiskLevel Level { get; set; }
    public string Category { get; set; }
    public string Description { get; set; }
    public string Recommendation { get; set; }
}
```

### 3. Schema Converter (結構轉換器)

**職責**: 將 SQL Server DDL 轉換為 PostgreSQL 相容的 DDL

```csharp
public interface ISchemaConverter
{
    Task<string> ConvertDDLAsync(string sqlServerDDL);
    Task<DataTypeMapping> MapDataTypeAsync(string sqlServerType);
    Task<string> ConvertConstraintsAsync(List<ConstraintInfo> constraints);
    Task<string> ConvertIndexesAsync(List<IndexInfo> indexes);
}

public class DataTypeMapping
{
    public string SqlServerType { get; set; }
    public string PostgreSQLType { get; set; }
    public bool RequiresConversion { get; set; }
    public string ConversionFunction { get; set; }
}

// 資料類型對應表
public static class DataTypeMappings
{
    public static readonly Dictionary<string, string> TypeMap = new()
    {
        { "NVARCHAR", "VARCHAR" },
        { "NTEXT", "TEXT" },
        { "DATETIME", "TIMESTAMP" },
        { "DATETIME2", "TIMESTAMP" },
        { "SMALLDATETIME", "TIMESTAMP" },
        { "BIT", "BOOLEAN" },
        { "TINYINT", "SMALLINT" },
        { "UNIQUEIDENTIFIER", "UUID" },
        { "VARBINARY", "BYTEA" },
        { "IMAGE", "BYTEA" },
        { "IDENTITY", "SERIAL" },
        { "BIGINT IDENTITY", "BIGSERIAL" }
    };
}
```

### 4. Data Migrator (資料遷移器)

**職責**: 執行實際的資料遷移，支援批次處理和錯誤恢復

```csharp
public interface IDataMigrator
{
    Task<DataMigrationResult> MigrateTableAsync(string tableName, MigrationOptions options);
    Task<bool> ValidateDataIntegrityAsync(string tableName);
    Task<long> GetRecordCountAsync(string tableName, string connectionString);
    Task<DataMigrationResult> MigrateInBatchesAsync(string tableName, int batchSize);
}

public class DataMigrationResult
{
    public string TableName { get; set; }
    public long RecordsMigrated { get; set; }
    public long RecordsFailed { get; set; }
    public TimeSpan Duration { get; set; }
    public List<DataMigrationError> Errors { get; set; }
}

public class MigrationOptions
{
    public int BatchSize { get; set; } = 1000;
    public int MaxRetries { get; set; } = 3;
    public TimeSpan CommandTimeout { get; set; } = TimeSpan.FromMinutes(30);
    public bool EnableParallelProcessing { get; set; } = true;
    public int MaxDegreeOfParallelism { get; set; } = Environment.ProcessorCount;
}
```

### 5. Code Converter (代碼轉換器)

**職責**: 轉換 .NET 應用程式中的 SQL Server 相關代碼

```csharp
public interface ICodeConverter
{
    Task<CodeConversionResult> ConvertConnectionStringsAsync(string projectPath);
    Task<CodeConversionResult> ConvertEntityFrameworkConfigAsync(string projectPath);
    Task<CodeConversionResult> ConvertSqlQueriesAsync(string projectPath);
    Task<CodeConversionResult> ConvertDataTypesAsync(string projectPath);
}

public class CodeConversionResult
{
    public List<FileModification> ModifiedFiles { get; set; }
    public List<ConversionWarning> Warnings { get; set; }
    public bool Success { get; set; }
}

public class FileModification
{
    public string FilePath { get; set; }
    public List<LineChange> Changes { get; set; }
    public string BackupPath { get; set; }
}
```

### 6. Validation Service (驗證服務)

**職責**: 驗證遷移結果的正確性和完整性

```csharp
public interface IValidationService
{
    Task<ValidationResult> ValidateDataConsistencyAsync(string tableName);
    Task<ValidationResult> ValidateSchemaIntegrityAsync();
    Task<ValidationResult> ValidatePerformanceAsync(List<string> testQueries);
    Task<ValidationResult> ValidateFunctionalityAsync(List<TestCase> testCases);
}

public class ValidationResult
{
    public bool IsValid { get; set; }
    public List<ValidationError> Errors { get; set; }
    public Dictionary<string, object> Metrics { get; set; }
    public string Summary { get; set; }
}
```

## 資料模型

### 遷移配置模型

```csharp
public class MigrationProject
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DatabaseConnection SourceDatabase { get; set; }
    public DatabaseConnection TargetDatabase { get; set; }
    public List<MigrationTask> Tasks { get; set; }
    public MigrationSettings Settings { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}

public class DatabaseConnection
{
    public string ConnectionString { get; set; }
    public DatabaseType Type { get; set; }
    public string Version { get; set; }
    public Dictionary<string, string> Properties { get; set; }
}

public class MigrationTask
{
    public string Id { get; set; }
    public string Name { get; set; }
    public TaskType Type { get; set; }
    public TaskStatus Status { get; set; }
    public Dictionary<string, object> Parameters { get; set; }
    public List<string> Dependencies { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
```

### 轉換規則模型

```csharp
public class ConversionRule
{
    public string Id { get; set; }
    public string Name { get; set; }
    public RuleType Type { get; set; }
    public string Pattern { get; set; }
    public string Replacement { get; set; }
    public List<RuleCondition> Conditions { get; set; }
    public int Priority { get; set; }
}

public class RuleCondition
{
    public string Property { get; set; }
    public ConditionOperator Operator { get; set; }
    public string Value { get; set; }
}
```