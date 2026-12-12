import {useAuth} from "react-oidc-context";
import {Alert, AppShell, Button, Center, Container, Group, Loader, Stack, Text, Title} from "@mantine/core";
import {DashboardPage} from "./pages/DashboardPage.tsx";

function App() {
    const auth = useAuth();

    if (auth.isLoading || auth.activeNavigator) {
        return <Center h="100vh">
            <Loader/>
        </Center>
    }

    if (auth.error) {
        return (
            <Center h="100vh">
                <Alert color="red" title="Не вдалося увійти">
                    <Stack gap="sm">
                        <Text size="sm">
                            Сервіс недоступний. Спробуйте пізніше
                        </Text>
                        <Button variant="light" color="red" onClick={() => void auth.signinRedirect()}>
                            Спробувати ще раз
                        </Button>
                    </Stack>
                </Alert>
            </Center>
        );
    }

    if (!auth.isAuthenticated) {
        return (
            <Center h="100vh">
                <Stack align="center" gap="xs">
                    <Title order={1}>Time2Pay</Title>
                    <Text c="dimmed">Облік робочих днів</Text>
                    <Button size="sm" mt="md" onClick={() => void auth.signinRedirect()}>
                        Увійти
                    </Button>
                </Stack>
            </Center>
        );
    }

    const profile = auth.user?.profile;

    return (
        <AppShell header={{height: 56}} padding="md">
            <AppShell.Header>
                <Group h="100%" px="md" justify="space-between">
                    <Title order={3}>Time2Pay</Title>
                    <Group gap="sm">
                        <Text size="sm" c="dimmed">{profile?.name ?? profile?.preferred_username}</Text>
                        <Button variant="subtle" size="compact-sm" onClick={() => void auth.signoutRedirect()}>
                            Вийти
                        </Button>
                    </Group>
                </Group>
            </AppShell.Header>
            <AppShell.Main>
                <Container size="md">
                    <DashboardPage/>
                </Container>
            </AppShell.Main>
        </AppShell>
    );
}

export default App;
