//*****************************************************************************
//** 3336. Find the Number of Subsequences With Equal GCD           leetcode **
//*****************************************************************************

int subsequencePairCount(int* nums, int numsSize)
{
    const int MOD = 1000000007;
    const int MAX_VALUE = 200;

    long long* dp = calloc(
        (MAX_VALUE + 1) * (MAX_VALUE + 1),
        sizeof(long long)
    );

    long long* next = calloc(
        (MAX_VALUE + 1) * (MAX_VALUE + 1),
        sizeof(long long)
    );

    if (dp == NULL || next == NULL)
    {
        free(dp);
        free(next);
        return 0;
    }

    dp[0] = 1;

    for (int index = 0; index < numsSize; index++)
    {
        int value = nums[index];

        memset(
            next,
            0,
            (MAX_VALUE + 1) * (MAX_VALUE + 1) * sizeof(long long)
        );

        for (int gcd1 = 0; gcd1 <= MAX_VALUE; gcd1++)
        {
            for (int gcd2 = 0; gcd2 <= MAX_VALUE; gcd2++)
            {
                int position = gcd1 * (MAX_VALUE + 1) + gcd2;
                long long count = dp[position];

                if (count == 0)
                {
                    continue;
                }

                next[position] =
                    (next[position] + count) % MOD;

                int newGcd1;

                if (gcd1 == 0)
                {
                    newGcd1 = value;
                }
                else
                {
                    int a = gcd1;
                    int b = value;

                    while (b != 0)
                    {
                        int remainder = a % b;
                        a = b;
                        b = remainder;
                    }

                    newGcd1 = a;
                }

                int firstPosition =
                    newGcd1 * (MAX_VALUE + 1) + gcd2;

                next[firstPosition] =
                    (next[firstPosition] + count) % MOD;

                int newGcd2;

                if (gcd2 == 0)
                {
                    newGcd2 = value;
                }
                else
                {
                    int a = gcd2;
                    int b = value;

                    while (b != 0)
                    {
                        int remainder = a % b;
                        a = b;
                        b = remainder;
                    }

                    newGcd2 = a;
                }

                int secondPosition =
                    gcd1 * (MAX_VALUE + 1) + newGcd2;

                next[secondPosition] =
                    (next[secondPosition] + count) % MOD;
            }
        }

        long long* temp = dp;
        dp = next;
        next = temp;
    }

    long long retVal = 0;

    for (int gcd = 1; gcd <= MAX_VALUE; gcd++)
    {
        int position = gcd * (MAX_VALUE + 1) + gcd;

        retVal = (retVal + dp[position]) % MOD;
    }

    free(dp);
    free(next);

    return (int)retVal;
}