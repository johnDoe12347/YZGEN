<?php

namespace App\Repositories;

use App\Models\Student;
use App\Interfaces\StudentsInterface;
use App\Models\SchoolSession;
use App\Models\Students;
use Carbon\Carbon;
use Illuminate\Support\Facades\Auth;
use Illuminate\Support\Facades\DB;
use Symfony\Component\HttpFoundation\Request;

class StudentsRepository implements StudentsInterface
{
    public function all()
    {
        return Students::all();
    }

    public function paginate($perPage)
    {
        return Students::with(['regionState', 'distinct', 'township', 'schoolInfo'])
            ->orderBy('id', 'DESC')->paginate($perPage);
    }

    public function find($id)
    {
        return Students::findOrFail($id);
    }

    public function create(array $data)
    {
        return Students::create($data);
    }

    public function update($id, array $data)
    {
        $student = Students::findOrFail($id);
        return $student->update($data);
    }

    public function delete($id)
    {
        return Students::destroy($id);
    }

    public function deleteAllStudents()
    {
        DB::transaction(function () {

            (new StudentParentInfoRepository())->deleteAllParents();
            (new StudentAcademicInfoRepository())->deleteStudentAcademic();
            (new PromotionRepository())->deleteStudentPromotions();
            Students::query()->delete();
        });
    }

    public function allForSims($request, $current_school_session_id, $isPrint = false)
    {
        $query = Students::with([
            'parentInfo',
            'schoolInfo',
            'schoolInfo.regionState',
            'township',
            'promotions' => function ($q) use ($current_school_session_id) {
                $q->where('session_id', $current_school_session_id);
            }
        ])->where('is_inactive', 0); // Only include active students
        // check login user role and filter by distinct or township
        if (Auth::check() && Auth::user()->role === 'DistinctUserRole') {
            $query->where('distinct_id', Auth::user()->distinct_geo);
        } else if (Auth::check() && Auth::user()->role === 'TownshipUserRole') {
            $query->where('township_id', Auth::user()->township_id);
        }
        // Only students promoted in current session
        if ($current_school_session_id) {
            $query->whereHas('promotions', function ($q) use ($current_school_session_id) {
                $q->where('session_id', $current_school_session_id);
            });
        }
        // Search
        if ($request->filled('search')) {
            $search = $request->search;
            $query->where(function ($q) use ($search) {
                $q->where('student_name', 'like', "%{$search}%");
            });
        }
        if ($request->filled('school_organization')) {
            $query->whereHas('schoolInfo', function ($q) use ($request) {
                $q->where('school_organization', $request->school_organization);
            });
        }
        if ($request->filled('gender')) {
            $query->where('gender', $request->gender);
        }
        if ($request->filled('level')) {
            $query->where('level', $request->level);
        }
        if ($request->filled('region_state_id')) {
            $query->where('regions_state_id', $request->region_state_id);
        }
        if ($request->filled('distinct_id')) {
            $query->where('distinct_id', $request->distinct_id);
        }
        if ($request->filled('township_id')) {
            $query->where('township_id', $request->township_id);
        }
        if ($request->filled('school_info_id')) {
            $query->where('school_info_id', $request->school_info_id);
        }
        //  get all
        if ($isPrint) {
            $students = $query->get();
        } else {
            $students = $query->paginate(10)->withQueryString();
        }
        // Transform data
        $students->transform(function ($student) {
            $promotion = $student->promotions->first();
            if ($promotion) {
                $student->level = $promotion->level;
            }
            $student->age = $student->dob
                ? Carbon::parse($student->dob)->age
                : null;
            return $student;
        });
        return $students;
    }

    public function getMaxStudentNumber()
    {
        return Students::max('student_number');
    }
    // Inactive studnet
    public function inactiveStudent(int $student_id, array $data): bool
    {
        $inactivestudent = Students::where('id', $student_id)->first();
        if (!$inactivestudent) {
            return false;
        }
        $inactivestudent->is_inactive = $data['is_inactive'] ?? 1;
        $inactivestudent->reason = $data['reason'] ?? null;
        $inactivestudent->inactive_date  = $data['inactive_date'] ?? null;

        return $inactivestudent->save();
    }

    public function getInactiveStudent($request, $current_school_session_id, $isPrint = false)
    {
        $query = Students::with([
            'parentInfo',
            'schoolInfo',
            'schoolInfo.regionState',
            'township',
            'promotions' => function ($q) use ($current_school_session_id) {
                $q->where('session_id', $current_school_session_id);
            }
        ])->where('is_inactive', 1); // Only inactive students

        // Filter by current session promotions
        if ($current_school_session_id) {
            $query->whereHas('promotions', function ($q) use ($current_school_session_id, $request) {
                $q->where('session_id', $current_school_session_id);
                // Apply only to_date filter if provided
                // if ($request->filled('to_date')) {
                //     $to = Carbon::createFromFormat('d-m-Y', $request->to_date)->endOfDay();
                //     $q->where('created_at', '<=', $to);
                // }
                // Apply from_date filter if provided
                // if ($request->filled('from_date')) {
                //     $from = Carbon::createFromFormat('d-m-Y', $request->from_date)->startOfDay();
                //     $q->where('created_at', '>=', $from);
                // }
            });
        }
        // Organization filter
        if ($request->filled('school_organization')) {
            $query->whereHas('schoolInfo', function ($q) use ($request) {
                $q->where('school_organization', $request->school_organization);
            });
        }
        // Return collection or paginated
        $students = $isPrint ? $query->get() : $query->paginate(10)->withQueryString();
        // Transform data: level and age
        $students->transform(function ($student) {
            $promotion = $student->promotions->first();
            if ($promotion) {
                $student->level = $promotion->level;
            }
            $student->age = $student->dob
                ? Carbon::parse($student->dob)->age
                : null;
            return $student;
        });
        return $students;
    }

    public function exportExcelStudents($request, $current_school_session_id, $isExcel = false)
    {
        $query = Students::with([
            'parentInfo',
            'schoolInfo',
            'schoolInfo.regionState',
            'township',
            'promotions' => function ($q) use ($current_school_session_id) {
                $q->where('session_id', $current_school_session_id);
            }
        ])->where('is_inactive', 0); // Only include active students
        // Only students promoted in current session
        if (Auth::check() && Auth::user()->role === 'TownshipUserRole') {
            $query->where('township_id', Auth::user()->township_id);
        }
        if ($current_school_session_id) {
            $query->whereHas('promotions', function ($q) use ($current_school_session_id) {
                $q->where('session_id', $current_school_session_id);
            });
        }
        // Search
        if ($request->filled('search')) {
            $search = $request->search;
            $query->where(function ($q) use ($search) {
                $q->where('student_name', 'like', "%{$search}%");
            });
        }
        if ($request->filled('school_organization')) {
            $query->whereHas('schoolInfo', function ($q) use ($request) {
                $q->where('school_organization', $request->school_organization);
            });
        }
        if ($request->filled('gender')) {
            $query->where('gender', $request->gender);
        }
        if ($request->filled('level')) {
            $query->where('level', $request->level);
        }
        if ($request->filled('region_state_id')) {
            $query->where('regions_state_id', $request->region_state_id);
        }
        if ($request->filled('distinct_id')) {
            $query->where('distinct_id', $request->distinct_id);
        }
        if ($request->filled('township_id')) {
            $query->where('township_id', $request->township_id);
        }
        if ($request->filled('school_info_id')) {
            $query->where('school_info_id', $request->school_info_id);
        }
        //  get all
        if ($isExcel) {
            $students = $query->get();
        } else {
            $students = $query->paginate(10)->withQueryString();
        }
        // Transform data
        $students->transform(function ($student) {
            $promotion = $student->promotions->first();
            if ($promotion) {
                $student->level = $promotion->level;
            }
            $student->age = $student->dob ? Carbon::parse($student->dob)->age : null;
            return $student;
        });
        return $students;
    }

    public function storeDocuments($files, $studentId, $sessionId)
    {
        if (!$files) {
            return;
        }

        $user = auth()->user();
        $folderPath = 'students/docs/' . $studentId;

        foreach ($files as $file) {

            $originalName = $file->getClientOriginalName();

            $path = $file->storeAs(
                $folderPath,
                $originalName,
                'public'
            );

            // Check if document already exists for this student and session
            $existing = DB::table('student_documents')
                ->where('student_id', $studentId)
                ->where('document_name', $originalName)
                ->where('session_id', $sessionId)
                ->first();

            if ($existing) {
                // Update existing document
                DB::table('student_documents')
                    ->where('id', $existing->id)
                    ->update([
                        'mime_type'   => $file->getClientMimeType(),
                        'file_path'   => $path,
                        'file_size'   => $file->getSize(),
                        'uploaded_by' => $user->id,
                        'updated_at'  => now(),
                    ]);
            } else {
                // Insert new document
                DB::table('student_documents')->insert([
                    'student_id'    => $studentId,
                    'document_name' => $originalName,
                    'mime_type'     => $file->getClientMimeType(),
                    'file_path'     => $path,
                    'file_size'     => $file->getSize(),
                    'uploaded_by'   => $user->id,
                    'session_id'    => $sessionId,
                    'created_at'    => now(),
                ]);
            }
        }
    }
}
