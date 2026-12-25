import { defineContract, t } from "@mindattic/electron-bridge/contract";

/** Who a connection is signed in as. */
const user = t
  .object({
    name: t.string(),
    roles: t.array(t.string()),
    site: t.nullable(t.string()).describe("The site the user works on; null when the account is not tied to one."),
  })
  .named("AuthUser");

/**
 * The one contract both sides are typed by: the renderer's host hooks and the Bridge methods of src/IdeaCms.Blazor.
 * A signed-out connection may call only these methods.
 */
export default defineContract({
  name: "IdeaCms",
  namespace: "IdeaCms.Contract",
  methods: {
    "app.info": {
      params: t.object({}),
      result: t.object({
        name: t.string(),
        version: t.string(),
        protocol: t.integer().describe("The Bridge protocol version the host speaks."),
        capabilities: t.array(t.string()),
      }),
      description: "Names the host and what it supports.",
    },
    "auth.status": {
      params: t.object({}),
      result: t.object({ signedIn: t.boolean() }),
      description: "Whether this connection is signed in.",
    },
    "auth.signIn": {
      params: t.object({ userName: t.string(), password: t.string() }),
      result: t.object({
        status: t.enum(["success", "mfaRequired", "failed"]),
        user: t.optional(user).describe("Set when status is success."),
      }),
      description: "Signs this connection in with an IdeaCms account.",
    },
    "auth.signOut": {
      params: t.object({}),
      result: t.object({}),
      description: "Signs this connection out.",
    },
    "auth.me": {
      params: t.object({}),
      result: user,
      description: "The signed-in user; an unauthorized error when signed out.",
    },
  },
  state: {},
});
