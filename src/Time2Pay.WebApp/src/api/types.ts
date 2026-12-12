import type {components} from "./schema";

export type EmploymentModel = components["schemas"]["EmploymentModel"];

export type WorkDayModel = components["schemas"]["WorkDayModel"];

export type DayType = components["schemas"]["DayType"];

// "None" — службове значення бека, у UI не показується
export const DAY_TYPES: Record<Exclude<DayType, "None">, { label: string; color: string }> = {
    Work: {label: "Робочий", color: "blue"},
    Vacation: {label: "Відпустка", color: "teal"},
    SickLeave: {label: "Лікарняний", color: "orange"},
    DayOff: {label: "Вихідний", color: "gray.5"},
};

