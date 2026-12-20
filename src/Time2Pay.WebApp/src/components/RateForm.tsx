import {Group, NumberInput, SegmentedControl, Select, Stack, Text} from "@mantine/core";
import {useForm} from "@mantine/form";
import type {components} from "../api/schema";
import {DateField} from "./DateField.tsx";
import {type Deletion, FormActions} from "./FormActions.tsx";
import {type CompensationRateModel, CURRENCIES, type Currency, RATE_TYPES, type RateType} from "../api/types.ts";

export type CreateRateModel = components["schemas"]["CreateCompensationRateModel"];

type Props = {
    rate?: CompensationRateModel;
    onSubmit: (values: CreateRateModel) => void;
    onCancel: () => void;
    loading?: boolean;
    deletion?: Deletion;
};

// PrecisionScale(12, 2) на беку: до 10 цифр перед комою і 2 після
const MAX_AMOUNT = 9_999_999_999.99;

export function RateForm({rate, onSubmit, onCancel, loading, deletion}: Props) {
    const form = useForm({
        initialValues: {
            rateType: (rate?.rateType ?? "Hourly") as RateType,
            amount: rate?.amount ?? "",
            currency: (rate?.currency ?? "Uah") as Currency,
            start: rate?.period.start ?? null,
            end: rate?.period.end ?? null,
        },
        // Ті самі правила, що в CompensationRateValidatorBase на беку
        validate: {
            amount: (v) => {
                if (!(Number(v) > 0)) return "Вкажіть суму більшу за 0";
                return Number(v) > MAX_AMOUNT ? "Завелика сума" : null;
            },
            start: (v) => (v ? null : "Вкажіть дату початку"),
            // рядки YYYY-MM-DD порівнюються як дати
            end: (v, values) => (v && values.start && v < values.start ? "Не раніше дати початку" : null),
        },
    });

    return (
        <form onSubmit={form.onSubmit((v) => onSubmit({
            rateType: v.rateType,
            amount: Number(v.amount),
            currency: v.currency,
            period: {start: v.start!, end: v.end},
        }))}>
            <Stack>
                <Stack gap={6}>
                    <SegmentedControl
                        fullWidth
                        aria-label="Тип ставки"
                        data={Object.entries(RATE_TYPES).map(([value, {label}]) => ({value, label}))}
                        {...form.getInputProps("rateType")}
                    />
                    {form.values.rateType === "Monthly" && (
                        <Text size="sm" c="dimmed">
                            Ставка збережеться, але зарплата за нею поки не рахується. Функціонал ще в розробці.
                        </Text>
                    )}
                </Stack>
                <Group grow align="flex-start">
                    <NumberInput
                        label={RATE_TYPES[form.values.rateType].amountLabel}
                        withAsterisk
                        data-autofocus
                        min={0}
                        decimalScale={2}
                        decimalSeparator=","
                        allowedDecimalSeparators={[",", "."]}
                        thousandSeparator=" "
                        hideControls
                        {...form.getInputProps("amount")}
                    />
                    <Select
                        label="Валюта"
                        allowDeselect={false}
                        data={Object.entries(CURRENCIES).map(([value, label]) => ({value, label}))}
                        {...form.getInputProps("currency")}
                    />
                </Group>
                <Group grow align="flex-start">
                    <DateField label="Діє з" withAsterisk {...form.getInputProps("start")}/>
                    <DateField label="Діє до" description="Порожньо, якщо діє зараз" clearable
                               minDate={form.values.start ?? undefined}
                               {...form.getInputProps("end")}/>
                </Group>
                <FormActions submitLabel={rate ? "Зберегти" : "Додати"} onCancel={onCancel} loading={loading}
                             deletion={deletion}/>
            </Stack>
        </form>
    );
}
