const MINIMUM_SUBMIT_FEEDBACK_MS = 1000

export const waitForMinimumSubmitFeedback = async (startedAt: number): Promise<void> => {
  const remainingMs = MINIMUM_SUBMIT_FEEDBACK_MS - (Date.now() - startedAt)
  if (remainingMs > 0) {
    await new Promise<void>((resolve) => window.setTimeout(resolve, remainingMs))
  }
}
