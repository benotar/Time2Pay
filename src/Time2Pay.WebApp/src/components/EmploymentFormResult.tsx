import {Button, Group, Stack, Textarea, TextInput} from "@mantine/core";
import {DateInput} from "@mantine/dates";
import {useForm} from "@mantine/form";

// Форма CreateEmploymentModel; дати у форматі "YYYY-MM-DD", як DateOnly на беку
export type EmploymentFormResult = {
    name: string;
    description: string | null;
    period: { start: string; end: string | null };
};

type Props = {
    onSubmit: (values: EmploymentFormResult) => void;
    onCancel: () => void;
    loading?: boolean;
};

export function EmploymentForm({onSubmit, onCancel, loading}: Props) {
    const form = useForm({
        initialValues: {
            name: "",
            description: "",
            start: null as string | null,
            end: null as string | null,
        },
        validate: {
            name: (v) => (v.trim() ? null : "Вкажіть назву"),
            start: (v) => (v ? null : "Вкажіть дату початку"),
            // рядки YYYY-MM-DD порівнюються як дати
            end: (v, values) => (v && values.start && v < values.start ? "Не раніше дати початку" : null),
        },
    });

    return (
        <form onSubmit={form.onSubmit((v) => onSubmit({
            name: v.name.trim(),
            description: v.description.trim() || null,
            period: {start: v.start!, end: v.end},
        }))}>
            <Stack>
                <TextInput label="Назва" placeholder="Наприклад, ТОВ «Ромашка»" withAsterisk data-autofocus
                           {...form.getInputProps("name")}/>
                <Textarea label="Опис" autosize minRows={2} {...form.getInputProps("description")}/>
                <Group grow align="flex-start">
                    <DateInput label="Дата початку" withAsterisk valueFormat="DD.MM.YYYY" placeholder="дд.мм.рррр"
                               {...form.getInputProps("start")}/>
                    <DateInput label="Дата завершення" description="Порожньо, якщо працюєте зараз"
                               inputWrapperOrder={["label", "input", "description", "error"]}
                               valueFormat="DD.MM.YYYY" placeholder="дд.мм.рррр" clearable
                               minDate={form.values.start ?? undefined}
                               {...form.getInputProps("end")}/>
                </Group>
                <Group justify="flex-end" mt="sm">
                    <Button variant="default" onClick={onCancel}>Скасувати</Button>
                    <Button type="submit" loading={loading}>Додати</Button>
                </Group>
            </Stack>
        </form>
    );
}
