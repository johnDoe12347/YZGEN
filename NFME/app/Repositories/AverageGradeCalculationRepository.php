<?php

namespace App\Repositories;

use App\Interfaces\AverageGradeCalculationInterface;

class AverageGradeCalculationRepository implements AverageGradeCalculationInterface
{

    /**
     * Return the most frequent grade from an array of grades.
     * If there's a tie, choose the highest grade by priority A > B > C > D.
     */
    public function majorityGradeFromArray(array $grades): string
    {
        $counts = array_count_values($grades);
        $maxCount = max($counts);

        // find candidates that have the max count
        $candidates = array_keys(array_filter($counts, function ($v) use ($maxCount) {
            return $v === $maxCount;
        }));

        // priority order
        $priority = ['A', 'B', 'C', 'D'];

        // pick highest priority among candidates
        foreach ($priority as $p) {
            if (in_array($p, $candidates, true)) {
                return $p;
            }
        }

        // fallback (shouldn't happen)
        return $candidates[0] ?? '';
    }
}
