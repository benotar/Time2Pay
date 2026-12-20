import {UserManager} from "oidc-client-ts";

const userManager = new UserManager({
    authority: import.meta.env.VITE_KEYCLOAK_AUTHORITY,
    client_id: "time2pay-webapp",
    redirect_uri: window.location.origin,
    post_logout_redirect_uri: window.location.origin,
    automaticSilentRenew: true
});

export default userManager;
