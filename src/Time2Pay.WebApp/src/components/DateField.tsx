import {DateInput, DatePickerInput} from "@mantine/dates";
import {useMediaQuery} from "@mantine/hooks";
import type {ReactNode} from "react";

type Props = {
    label: string;
    description?: string;
    withAsterisk?: boolean;
    clearable?: boolean;
    minDate?: string;
    value?: string | null;
    onChange?: (value: string | null) => void;
    onFocus?: () => void;
    onBlur?: () => void;
    error?: ReactNode;
};

export function DateField(props: Props) {
    const isTouch = useMediaQuery("(pointer: coarse)", undefined, {getInitialValueInEffect: false});

    const common = {
        ...props,
        valueFormat: "DD.MM.YYYY",
        inputWrapperOrder: ["label", "input", "description", "error"] as ("label" | "input" | "description" | "error")[],
    };

    return isTouch
        ? <DatePickerInput {...common} placeholder="Виберіть дату" dropdownType="modal"
                           // returnFocus: інакше фокус повертається в текстове поле форми й знову відкриває клавіатуру
                           modalProps={{centered: true, title: props.label, withCloseButton: true, returnFocus: false}}/>
        : <DateInput {...common} placeholder="дд.мм.рррр"/>;
}
