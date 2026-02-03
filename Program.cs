//*****************************************************************************
//** 3637. Trionic Array I                                          leetcode **
//*****************************************************************************
//** Three slopes I chased through numbers’ climb and fall,                  **
//** A peak, a dip, then rise to crown them all.                             **
//** One rogue comparison led me astray,                                     **
//** Till neighbor met neighbor and showed the way.                          **
//*****************************************************************************

bool isTrionic(int* nums, int numsSize) {
    int n = numsSize;
    int first = 0;
    while(first < n - 2 && nums[first] < nums[first + 1])
    {
        first++;
    }
    if(first == 0 || first == n - 1)
    {
        return false;
    }

    int valley = first;
    while(valley < n - 1 && nums[valley] > nums[valley + 1])
    {
        valley++;
    }
    if(valley == first || valley == n - 1)
    {
        return false;
    }
    int current = valley;
    while(current < n - 1 && nums[current] < nums[current + 1])
    {
        current++;
    }
    
    return current == n - 1;
}