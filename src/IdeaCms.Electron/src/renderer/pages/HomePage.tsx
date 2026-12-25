import { EmptyState, useConnectionState } from "@mindattic/electron-react";

/** The empty shell's one page: whether the IdeaCms host answers, and what to do when it doesn't. */
export function HomePage() {
  const { state, attempt } = useConnectionState();
  if (state === "open") {
    return <EmptyState title="Connected to IdeaCms" description="This app has no screens yet." />;
  }
  // "Retry now" passes through "connecting" with its attempt number, so only the first look has none.
  if (state === "reconnecting" || state === "down" || attempt > 0) {
    return (
      <EmptyState
        title="Can't reach the IdeaCms host"
        description="It isn't running, or the running version can't talk to this app yet. Start IdeaCms and this window connects on its own."
      />
    );
  }
  return <EmptyState title="Looking for the IdeaCms host..." />;
}
