import {UserManager} from "oidc-client-ts";

const userManager = new UserManager({
    authority: "http://localhost:8080/realms/time2pay",
    client_id: "time2pay-webapp",
    redirect_uri: "http://localhost:5173",
    post_logout_redirect_uri: "http://localhost:5173",
    automaticSilentRenew: true
});

export default userManager;
