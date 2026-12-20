import {Alert, Button, Group, Stack, Text} from "@mantine/core";
import {useState} from "react";

export type Deletion = {
    question: string;
    onConfirm: () => void;
    loading: boolean;
};

type Props = {
    submitLabel: string;
    onCancel: () => void;
    loading?: boolean;
    deletion?: Deletion;
};

// Кнопки внизу форми. Видалення спершу перепитує, бо повернути запис з інтерфейсу не можна
export function FormActions({submitLabel, onCancel, loading, deletion}: Props) {
    const [confirming, setConfirming] = useState(false);

    if (deletion && confirming) {
        return (
            <Alert color="red" variant="outline" mt="sm">
                <Stack gap="sm">
                    <Text size="sm">{deletion.question}</Text>
                    <Group justify="flex-end" gap="xs">
                        <Button variant="default" disabled={deletion.loading} onClick={() => setConfirming(false)}>
                            Не видаляти
                        </Button>
                        <Button color="red" loading={deletion.loading} onClick={deletion.onConfirm}>Видалити</Button>
                    </Group>
                </Stack>
            </Alert>
        );
    }

    return (
        <Group justify="flex-end" gap="xs" mt="sm">
            {deletion && (
                <Button variant="subtle" color="red" px="xs" mr="auto" disabled={loading}
                        onClick={() => setConfirming(true)}>
                    Видалити
                </Button>
            )}
            <Button variant="default" onClick={onCancel}>Скасувати</Button>
            <Button type="submit" loading={loading}>{submitLabel}</Button>
        </Group>
    );
}
