using System;
using System.Collections.Generic;
using UnityEngine;

// Fills in the player's emotional tone before the next question is picked, so
// ResponseBranching can steer toward support or healthy-use topics.
// Plain C#: the classifier is passed in, so tests can use a fake.
public static class ToneTailoring
{
    public static bool HasTone(CheckpointCycleVars cycle)
    {
        return cycle?.emotion != null && !string.IsNullOrEmpty(cycle.emotion.overallValence);
    }

    // Returns the cycle unchanged if it already has a tone or nothing has been answered.
    // Otherwise returns a copy with the tone of the answers so far, so a partial result
    // is never saved and the tone is read again after the next answer.
    public static CheckpointCycleVars WithTone(
        CheckpointCycleVars cycle,
        Func<List<CheckpointQuestionData>, ReflectionEmotionResult> classify)
    {
        if (cycle?.questions == null || classify == null || HasTone(cycle))
            return cycle;

        List<CheckpointQuestionData> answered = cycle.questions.FindAll(q =>
            q != null && q.status == QuestionStatus.Answered && !string.IsNullOrWhiteSpace(q.answerText));
        if (answered.Count == 0)
            return cycle;

        CheckpointCycleVars copy = JsonUtility.FromJson<CheckpointCycleVars>(JsonUtility.ToJson(cycle));
        copy.emotion = classify(answered) ?? new ReflectionEmotionResult();
        return copy;
    }
}
