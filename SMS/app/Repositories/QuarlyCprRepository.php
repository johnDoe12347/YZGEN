<?php

namespace App\Repositories;

use App\Models\QuarlyCpr;

class QuarlyCprRepository
{
    public function getByClassAndType($classId, $sessionId)
    {
        return
            QuarlyCpr::where('class_id', $classId)->where('session_id', $sessionId)->get()->groupBy(['student_id', 'course_id', 'chapter_end_type_id']);
    }

    public function create(array $rows)
    {
        foreach ($rows as $row) {
            QuarlyCpr::updateOrInsert(
                [
                    'student_id' => $row['student_id'],
                    'class_id' => $row['class_id'],
                    'course_id' => $row['course_id'],
                    'chapter_end_type_id' => $row['chapter_end_type_id'],
                ],
                $row
            );
        }
    }

    public function findById($id)
    {
        return QuarlyCpr::findOrFail($id);
    }

    public function update($id, array $data)
    {
        return QuarlyCpr::where('id', $id)->update($data);
    }

    public function delete($id)
    {
        return QuarlyCpr::destroy($id);
    }
  public function getBySessionAndClass(
    $sessionId,
    $classId = null,
    $search = null,
    $chapter_end_type_id = null,
    $fromDate = null,
    $toDate = null
) {
    $query = QuarlyCpr::with(['student.promotion', 'course', 'chapterEndType'])
        ->where('session_id', $sessionId);

    if ($classId) {
        $query->where('class_id', $classId);
    }

    if ($chapter_end_type_id) {
        $query->where('chapter_end_type_id', $chapter_end_type_id);
    }

    // ✅ DATE FILTER
    if ($fromDate && $toDate) {
        $query->whereBetween('date', [$fromDate, $toDate]);
    } elseif ($fromDate) {
        $query->whereDate('date', '>=', $fromDate);
    } elseif ($toDate) {
        $query->whereDate('date', '<=', $toDate);
    }

    if ($search) {
        $query->whereHas('student', function ($q) use ($search) {
            $q->where('first_name', 'like', "%$search%")
              ->orWhere('last_name', 'like', "%$search%");
        });
    }

    return $query->orderBy('student_id')->paginate(10);
}

    public function getQuarlyCprByType($chapter_end_type_id, $session_id, $student_id)
    {
        $query = QuarlyCpr::with(['student.promotion', 'course', 'chapterEndType'])
            ->where('session_id', $session_id)->where('student_id', $student_id);
        if ($chapter_end_type_id) {
            $query->where('chapter_end_type_id', $chapter_end_type_id);
        }
        $records = $query->get();

        // Group by course_id
        return $records->groupBy('course_id');
    }
}
