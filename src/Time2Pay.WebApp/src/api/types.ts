import type {components} from "./schema";

export type EmploymentModel = components["schemas"]["EmploymentModel"];

export type WorkDayModel = components["schemas"]["WorkDayModel"];

export type DayType = components["schemas"]["DayType"];

export type SalaryType = Exclude<components["schemas"]["SalaryType"], "None">;

export type WorkDayStatisticsModel = components["schemas"]["WorkDayStatisticsModel"];

export const SALARY_TYPES: Record<SalaryType, { label: string; salaryLabel: string }> = {
    Expected: {label: "Очікувана", salaryLabel: "Очікувана зарплата"},
    Actual: {label: "Фактична", salaryLabel: "Фактична зарплата"},
};

export type CompensationRateModel = components["schemas"]["CompensationRateModel"];

export type RateType = Exclude<components["schemas"]["RateType"], "None">;

export type Currency = Exclude<components["schemas"]["Currency"], "None">;

export const RATE_TYPES: Record<RateType, { label: string; amountLabel: string }> = {
    Hourly: {label: "За годину", amountLabel: "Сума за годину"},
    Monthly: {label: "За місяць", amountLabel: "Сума за місяць"},
};

export const CURRENCIES: Record<Currency, string> = {
    Uah: "Гривня, ₴",
    Usd: "Долар, $",
    Eur: "Євро, €",
};

export const STATISTICS_ERRORS = {
    noRate: "CompensationRate.NotFound",
    noWorkDays: "WorkDayErrors.NotFound",
} as const;

export const DAY_TYPES: Record<Exclude<DayType, "None">, { label: string; color: string }> = {
    Work: {label: "Робочий", color: "blue"},
    Vacation: {label: "Відпустка", color: "teal"},
    SickLeave: {label: "Лікарняний", color: "orange"},
    DayOff: {label: "Вихідний", color: "gray.5"},
};

