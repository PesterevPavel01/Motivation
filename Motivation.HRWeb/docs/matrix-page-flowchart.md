# Блок-схема алгоритма работы страницы «Матрица»

Схема описывает жизненный цикл загрузки данных, фильтрации, расчёта показателей KPI, формирования итоговых строк через `IMatrixSummaryBuilder` и пересчёта при ручном редактировании факта.

```mermaid
flowchart TD
    Start(["Открытие страницы «Матрица»"]) --> Init["OnInitializedAsync: FilterViewModel.LoadEmployeesAsync"]
    Init --> LoadEmps["Запрос GetAllEmployees через IMediator"]
    LoadEmps --> WaitFilter["Ожидание выбора фильтра: Сотрудник, Должность, Месяц, Год"]
    WaitFilter -->|"Выбор сотрудника"| EmpChanged["FilterViewModel.OnEmployeeChanged: обновление списка должностей"]
    EmpChanged --> WaitFilter

    WaitFilter -->|"Нажатие «Применить»"| Apply["Home.ApplyFilter -> HomeViewModel.LoadDataAsync"]
    Apply --> Reset["Сброс: SummaryRows = пусто, _currentContext = null"]
    Reset --> CheckEmp{"employeeCode задан?"}
    CheckEmp -->|"Нет"| ErrEmp["ErrorMessage = Выберите сотрудника"]
    CheckEmp -->|"Да"| SetLoad["IsLoading = true"]

    SetLoad --> FetchData["Запрос GetAllEmployees и поиск employee и position"]
    FetchData --> Found{"Сотрудник и должность найдены?"}
    Found -->|"Нет"| ErrFound["Установка ErrorMessage"]
    ErrFound --> EndLoad["IsLoading = false -> NotifyStateChanged"]

    Found -->|"Да"| LeftTable["BuildLeftTableAsync: Норма часов, Отработано, Оклад, Надбавка, Итого по окладу, Премия"]
    LeftTable --> KpiTable["BuildKpiTableAsync: формирование KpiTableData за период"]
    KpiTable --> BuildCtx["Создание MatrixSummaryContext"]
    BuildCtx --> RunBuilder["MatrixSummaryBuilder.Build: сортировка IMatrixSummaryRowProvider по Order"]
    RunBuilder --> Deductions["DeductionSummaryRowProvider (Order = 10): сумма DeductionHistory выбранной должности за Месяц и Год"]
    Deductions --> SetSummary["Запись результата в SummaryRows"]
    SetSummary --> EndLoad

    EndLoad --> Render{"KpiTableData пуста?"}
    Render -->|"Да"| EmptyMsg["Сообщение: Нет данных для отображения"]
    Render -->|"Нет"| DrawTables["Отрисовка: левая таблица, строки KpiTableData, цикл SummaryRows"]

    DrawTables -->|"Редактирование ручного Факта в EditableFactCell"| SaveFact["HomeViewModel.EditFactCellCompleted"]
    SaveFact --> SaveOk{"Сохранение успешно?"}
    SaveOk -->|"Нет"| FactErr["ErrorMessage = result.ErrorMessage"]
    SaveOk -->|"Да"| UpdateFact["Обновление row.Fact = result.NewValue"]
    UpdateFact --> RecalcSummary["Обновление KpiRows в _currentContext и пересчёт SummaryRows через IMatrixSummaryBuilder"]
    RecalcSummary --> RefreshUI["NotifyStateChanged -> обновление таблицы на экране"]
    FactErr --> RefreshUI
```
