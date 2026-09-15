<?php

namespace App\Http\Controllers;

use App\Models\RegionState;
use App\Models\Distinct;
use App\Models\StudentParentInfo;
use App\Traits\SchoolSession;
use App\Models\Township;
use App\Models\SchoolInfo;
use Illuminate\Http\Request;
use App\Interfaces\StudentsInterface;
use App\Models\Students;
use App\Repositories\PromotionRepository;
use App\Repositories\StudentParentInfoRepository;
use App\Interfaces\SchoolSessionInterface;
use App\Models\SchoolSession as ModelsSchoolSession;
use Carbon\Carbon;
use Illuminate\Support\Facades\DB;
use App\Exports\StudentsExport;
use App\Models\Semester;
use App\Models\StudentDocument;
use Maatwebsite\Excel\Facades\Excel;
use App\Traits\SchoolSession as TraitsSchoolSession;
use Illuminate\Support\Facades\Storage;

class StudentsController extends Controller
{
    use SchoolSession;
    use TraitsSchoolSession;
    protected $students;
    protected $schoolSessionRepository;

    public function __construct(StudentsInterface $students, SchoolSessionInterface $schoolSessionRepository)
    {
        $this->students = $students;
        $this->schoolSessionRepository = $schoolSessionRepository;
    }

    // List students
    public function index(Request $request)
    {
        $regionsStates = RegionState::all();
        $distincts = Distinct::all();
        $townships = Township::all();
        $current_school_session_id = $this->getSchoolCurrentSession();
        $academic_period_end_date = Carbon::parse(Semester::where('session_id', $current_school_session_id)->pluck('end_date')->first());
        $students = $this->students->allForSims($request, $current_school_session_id);
        $organizations = SchoolInfo::all()->pluck('school_organization')->unique();
        $levels = Students::select('level')->distinct()->pluck('level');
        // Map over the items inside the paginator
        $students->getCollection()->transform(function ($student) {
            $student->age = $student->dob ? Carbon::parse($student->dob)->age : null;
            return $student;
        });
        return view('students.list', compact('students', 'organizations', 'regionsStates', 'distincts', 'townships', 'levels', 'academic_period_end_date'));
    }

    // public function print(Request $request)
    // {
    //     $students = Students::with('parentInfo', 'schoolInfo', 'schoolInfo.regionState')->get();
    //     return view('students.print', compact('students'));
    // }

    public function print(Request $request)
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        //get current student session from promotion first
        // Use repository to get filtered students
        $students = $this->students->allForSims($request, $current_school_session_id, true);
        $session_year = $current_school_session_id
            ? ModelsSchoolSession::where('id', $current_school_session_id)->value('session_name') : null;
        return view('students.print', compact('students', 'session_year'));
    }

    public function create()
    {
        $user = auth()->user();
        $regions = collect();
        $distincts = collect();
        $townships = collect();
        $schools = collect();
        $organizations = collect();
        if ($user->role === 'TownshipUserRole') {
            $townships = Township::where('id', $user->township_id)->get();
            $schools = SchoolInfo::where('township_id', $user->township_id)->get();
            $organizations = SchoolInfo::where('township_id', $user->township_id)
                ->pluck('school_organization')
                ->unique()
                ->values();
            if ($townships->isNotEmpty()) {
                $distincts = Distinct::where('id', $townships->first()->distinct_id)->get();
                if ($distincts->isNotEmpty()) {
                    $regions = RegionState::where(
                        'id',
                        $distincts->first()->region_state_id
                    )->get();
                }
            }
        } elseif ($user->role === 'DistinctUserRole') {
            $distincts = Distinct::where('id', $user->distinct_geo)->get();
            $townships = Township::where('distinct_id', $user->distinct_geo)->get();
            $schools = SchoolInfo::whereIn(
                'township_id',
                $townships->pluck('id')
            )->get();
            $organizations = SchoolInfo::whereIn(
                'township_id',
                $townships->pluck('id')
            )
                ->pluck('school_organization')
                ->unique()
                ->values();
            if ($distincts->isNotEmpty()) {
                $regions = RegionState::where(
                    'id',
                    $distincts->first()->region_state_id
                )->get();
            }
        } else {
            $regions = RegionState::all();
            $distincts = Distinct::all();
            $townships = Township::all();
            $schools = SchoolInfo::all();
            $organizations = SchoolInfo::pluck('school_organization')
                ->unique()
                ->values();
        }

        return view('students.add', compact(
            'regions',
            'distincts',
            'townships',
            'schools',
            'organizations'
        ));
    }

    public function store(Request $request)
    {
        $request->validate(
            [
                'student_name'     => 'required|string',
                'photo'            => 'nullable|image|max:2048',
                'studentinfoAttachfile.*' => 'nullable|mimes:pdf,jpg,jpeg,png,doc,docx|max:2048',
                'nrc'              => 'nullable|string',
                'level'            => 'required|string',
                'dob'              => 'required|string',
                'gender'           => 'required|string',
                'school_organization' => 'required|string',
                'regions_state_id' => 'required|exists:regions_states,id',
                'distinct_id'      => 'required|exists:distincts,id',
                'township_id'      => 'required|exists:townships,id',
                'school_info_id'   => 'required|exists:school_infos,id',
                'father_name'      => 'required|string',
                'mother_name'      => 'required|string',
                'last_attended_school_name'     => 'nullable|string',
                'last_attended_school_township' => 'nullable|string',
                'last_attended_school_grade'     => 'nullable|string',
                'last_attended_school_year'      => 'nullable|string',
                'remark' => 'nullable|string',
            ],
            [
                'school_info_id.required' => __('localizationkeys.OrganizationRequired'),
                'school_organization.required' => __('localizationkeys.SchoolOrganizationRequired'),
                'distinct_id.required' => __('localizationkeys.DistinctRequired'),
                'township_id.required' => __('localizationkeys.TownshipRequired'),
                'regions_state_id' => __('localizationkeys.RegionRequired')
            ]
        );
        $data = $request->all();
        // Convert dob from d/m/Y to Y-m-d
        if (!empty($request->dob)) {
            $data['dob'] = Carbon::createFromFormat('d/m/Y', $request->dob)->format('Y-m-d');
        }
        // Get latest session ID
        $latestSessionId = ModelsSchoolSession::where('is_current_year', 1)->value('id');
        $data['session_id'] = $latestSessionId;
        // Upload photo if exists
        if ($request->hasFile('photo')) {
            $data['photo'] = $request->file('photo')->store('students', 'public');
        }
        // Generate student number
        $maxStudentNumber = $this->students->getMaxStudentNumber();
        $data['student_number'] = $maxStudentNumber ? $maxStudentNumber + 1 : 1;
        // Create student
        $student = $this->students->create($data);
        // Store parents' info
        $studentParentInfoRepository = new StudentParentInfoRepository();
        $studentParentInfoRepository->store($request, $student->id);
        // Assign class section
        $promotionRepository = new PromotionRepository();
        $promotionRepository->assignClassSection($request, $student->id, $latestSessionId);
        // Store Student Documents
        if ($request->hasFile('studentinfoAttachfile')) {
            $this->students->storeDocuments(
                $request->file('studentinfoAttachfile'),
                $student->id,
                $latestSessionId
            );
        }
        // Redirect
        return redirect()->route('student.list')->with('success', __('localizationkeys.StudentCreatedSuccessfully'));
    }
    // Edit form

    public function edit($id)
    {
        $user = auth()->user();
        $current_school_session_id = $this->getSchoolCurrentSession();
        if ($user->role === 'DistinctUserRole') {
            $student = Students::with([
                'parentInfo',
                'schoolInfo',
                'schoolInfo.regionState',
                'schoolInfo.distinct',
                'schoolInfo.township',
                'promotions' => function ($q) use ($current_school_session_id) {
                    $q->where('session_id', $current_school_session_id);
                }
            ])->where('id', $id)->whereHas('schoolInfo', function ($query) use ($user) {
                $query->where('distinct_id', $user->distinct_geo);
            })->firstOrFail();

            $organizations = SchoolInfo::where('distinct_id', $user->distinct_geo)
                ->pluck('school_organization')
                ->unique()
                ->values();
        } else {
            $student = Students::with([
                'parentInfo',
                'schoolInfo',
                'schoolInfo.regionState',
                'schoolInfo.distinct',
                'schoolInfo.township',
                'promotions' => function ($q) use ($current_school_session_id) {
                    $q->where('session_id', $current_school_session_id);
                }
            ])->findOrFail($id);

            $organizations = SchoolInfo::pluck('school_organization')
                ->unique()
                ->values();
        }
        $parentInfo = $student->parentInfo;

        return view('students.edit', compact('student', 'parentInfo', 'organizations'));
    }

    public function update(Request $request, $id)
    {
        $request->validate(
            [
                'student_name'     => 'required|string',
                'photo'            => 'nullable|image|max:2048',
                'studentinfoAttachfile.*' => 'nullable|mimes:pdf,jpg,jpeg,png,doc,docx|max:2048',
                'nrc'              => 'nullable|string',
                'level'            => 'required|string',
                'dob'              => 'required|string',
                'gender'           => 'required|string',
                'school_organization' => 'required|string',
                'regions_state_id' => 'required|exists:regions_states,id',
                'distinct_id'      => 'required|exists:distincts,id',
                'township_id'      => 'required|exists:townships,id',
                'school_info_id'   => 'required|exists:school_infos,id',
                'father_name'      => 'required|string',
                'mother_name'      => 'required|string',
                'last_attended_school_name'     => 'nullable|string',
                'last_attended_school_township' => 'nullable|string',
                'last_attended_school_grade'     => 'nullable|string',
                'last_attended_school_year'      => 'nullable|string',
                'remark' => 'nullable|string',
            ],
            [
                'school_info_id.required' => __('localizationkeys.OrganizationRequired'),
                'school_organization.required' => __('localizationkeys.SchoolOrganizationRequired'),
                'distinct_id.required' => __('localizationkeys.DistinctRequired'),
                'township_id.required' => __('localizationkeys.TownshipRequired'),
                'regions_state_id.required' => __('localizationkeys.RegionRequired')
            ]
        );

        $student = Students::findOrFail($id);
        $data = $request->all();

        // Convert dob from d/m/Y to Y-m-d
        if (!empty($request->dob)) {
            $data['dob'] = Carbon::createFromFormat('d/m/Y', $request->dob)->format('Y-m-d');
        }

        // Handle photo upload if exists
        if ($request->hasFile('photo')) {
            $data['photo'] = $request->file('photo')->store('students', 'public');
        }

        // Update student record
        $student->update($data);

        // Update parent info
        $studentParentInfoRepository = new StudentParentInfoRepository();
        $studentParentInfoRepository->update($request, $student->id);
        $promotionRepository = new PromotionRepository();
        $promotionRepository->update($request, $student->id);
        if ($request->hasFile('studentinfoAttachfile')) {
            $latestSessionId = ModelsSchoolSession::where('is_current_year', 1)->value('id');

            $this->students->storeDocuments(
                $request->file('studentinfoAttachfile'),
                $student->id,
                $latestSessionId
            );
        }
        // Handle deleted existing files (from edit form)
        if ($request->has('delete_attach_files')) {
            foreach ($request->delete_attach_files as $fileId) {
                $file = StudentDocument::find($fileId);
                if ($file) {
                    Storage::disk('public')->delete($file->file_path);
                    $file->delete();
                }
            }
        }
        return redirect()->route('student.list')
            ->with('success', __('localizationkeys.StudentUpdatedSuccessfully'));
    }

    // Delete student
    public function destroy($id)
    {
        $this->students->delete($id);

        return redirect()->route('students.index')
            ->with('success', __('localizationkeys.StudentDeletedSuccessfully'));
    }

    // Dependent dropdown: distincts by region
    public function getDistinctsByRegion(Request $request)
    {
        $distincts = Distinct::where('regions_state_id', $request->region_id)->get();
        return response()->json($distincts);
    }

    // Dependent dropdown: townships by distinct
    public function getTownshipsByState(Request $request)
    {
        $townships = Township::where('distinct_id', $request->distinct_id)->get();
        return response()->json($townships);
    }
    public function statesByOrg(Request $request)
    {
        $org = $request->org;

        $regionIds = SchoolInfo::where('school_organization', $org)->pluck('regions_state_id');
        $regionStates = RegionState::whereIn('id', $regionIds)->get();
        // dd($regionStates);
        return response()->json($regionStates);
    }
    public function distinctsByState(Request $request)
    {
        $stateId = $request->state_id;

        $distinctId = SchoolInfo::where('regions_state_id', $stateId)->pluck('distinct_id');
        $distincts = Distinct::whereIn('id', $distinctId)->get();
        // dd($distincts);
        return response()->json($distincts);
    }
    public function townshipByOrgandDistinctId(Request $request)
    {
        $org = $request->org;
        $distinctId = $request->distinct_id;

        $townshipIds = SchoolInfo::where('school_organization', $org)->where('distinct_id', $distinctId)->pluck('township_id');
        // dd($townshipIds);
        $townships = Township::whereIn('id', $townshipIds)->get();
        // dd($regionStates);
        return response()->json($townships);
    }
    public function townshipByDistinctId(Request $request)
    {
        $distinctId = $request->distinct_id;
        $townshipIds = SchoolInfo::where('distinct_id', $distinctId)->pluck('township_id');
        // dd($townshipIds);
        $townships = Township::whereIn('id', $townshipIds)->get();
        // dd($regionStates);
        return response()->json($townships);
    }

    public function schoolsByStateTownship(Request $request)
    {
        $schools = SchoolInfo::where('regions_state_id', $request->state_id)
            ->where('school_organization', $request->org)
            ->where('township_id', $request->township_id)
            ->get();
        // dd($schools);
        return response()->json($schools);
    }
    public function addressBySchoolInfoId(Request $request)
    {
        $address = SchoolInfo::where('id', $request->school_info_id)->pluck('address_detail');
        // dd($address);
        return response()->json($address);
    }

    public function showStudentProfile($id)
    {
        $student = Students::with('parentInfo', 'schoolInfo', 'schoolInfo.regionState', 'township')->findOrFail($id);
        $student->age = $student->dob ? Carbon::parse($student->dob)->age : null;
        return view('students.profile', compact('student'));
    }

    // public function bulkDelete(Request $request)
    // {
    //     $request->validate([
    //         'student_ids' => 'required|array',
    //     ]);

    //     Students::whereIn('id', $request->student_ids)->delete();

    //     return redirect()->route('student.list')
    //         ->with('success', 'Selected students deleted successfully.');
    // }

    public function deleteAll()
    {
        dd("hello delete");
        try {
            $this->students->deleteAllStudents();
            return back()->with('status', __('localizationkeys.AllStudentDeletedSuccessfully'));
        } catch (\Exception $e) {
            \Log::error("Error deleting student: " . $e->getMessage());
            // Return a user-friendly error message
            return back()->with('error', "We can't delete this record ");
        }
    }

    public function statesByOrganizationByRole(Request $request)
    {
        try {
            $org = $request->query('org');
            $role = $request->query('role');

            $user = auth()->user();
            if (!$user) {
                return response()->json(['error' => 'User not authenticated'], 401);
            }

            if ($role === 'TownshipUserRole') {
                $regionIds = SchoolInfo::where('school_organization', $org)
                    ->where('township_id', $user->township_id)
                    ->pluck('regions_state_id')
                    ->unique();
            } elseif ($role === 'DistinctUserRole') {
                $regionIds = SchoolInfo::where('school_organization', $org)
                    ->where('distinct_id', $user->distinct_geo)
                    ->pluck('regions_state_id')
                    ->unique();
            } else {
                $regionIds = SchoolInfo::where('school_organization', $org)
                    ->pluck('regions_state_id')
                    ->unique();
            }

            $regionStates = RegionState::whereIn('id', $regionIds)->get();

            return response()->json($regionStates);
        } catch (\Throwable $e) {
            \Log::error('StatesByOrganizationByRole Error: ' . $e->getMessage());
            return response()->json(['error' => 'Something went wrong'], 500);
        }
    }

    public function distinctsByStateByRole(Request $request)
    {
        try {
            $stateId = $request->query('state_id');
            $role = $request->query('role');

            $user = auth()->user();
            if (!$user) {
                return response()->json(['error' => 'User not authenticated'], 401);
            }

            if ($role === 'TownshipUserRole') {
                $distinctIds = collect([$user->distinct_geo]);
            } elseif ($role === 'DistinctUserRole') {
                $distinctIds = SchoolInfo::where('regions_state_id', $stateId)
                    ->where('distinct_id', $user->distinct_geo)
                    ->pluck('distinct_id')
                    ->unique();
            } else {
                $distinctIds = SchoolInfo::where('regions_state_id', $stateId)
                    ->pluck('distinct_id')
                    ->unique();
            }

            $distincts = Distinct::whereIn('id', $distinctIds)->get();

            return response()->json($distincts);
        } catch (\Throwable $e) {
            \Log::error('DistinctsByStateByRole Error: ' . $e->getMessage());
            return response()->json(['error' => 'Something went wrong'], 500);
        }
    }

    public function townshipByOrgAndDistinctByRole(Request $request)
    {
        try {
            $org = $request->query('org');
            $distinctId = $request->query('distinct_id');
            $role = $request->query('role');

            $user = auth()->user();
            if (!$user) {
                return response()->json(['error' => 'User not authenticated'], 401);
            }

            if ($role === 'TownshipUserRole') {
                $townshipIds = collect([$user->township_id]);
            } elseif ($role === 'DistinctUserRole') {
                $townshipIds = SchoolInfo::where('distinct_id', $user->distinct_geo)
                    ->pluck('township_id')
                    ->unique();
            } else {
                $townshipIds = SchoolInfo::where('distinct_id', $distinctId)
                    ->pluck('township_id')
                    ->unique();
            }

            $townships = Township::whereIn('id', $townshipIds)->get();

            return response()->json($townships);
        } catch (\Throwable $e) {
            \Log::error('TownshipsByOrgDistinctByRole Error: ' . $e->getMessage());
            return response()->json(['error' => 'Something went wrong'], 500);
        }
    }

    public function schoolsByStateAndTownshipByRole(Request $request)
    {
        try {
            $stateId = $request->query('state_id');
            $townshipId = $request->query('township_id');
            $org = $request->query('org');
            $role = $request->query('role');
            $user = auth()->user();
            if (!$stateId || !$townshipId || !$org) {
                return response()->json(['error' => 'Missing parameters'], 400);
            }

            if ($role === 'TownshipUserRole') {
                $schools = SchoolInfo::where('regions_state_id', $stateId)
                    ->where('township_id', $user->township_id)
                    ->where('distinct_id', $user->distinct_geo)
                    ->where('school_organization', $org)
                    ->get();
            } elseif ($role === 'DistinctUserRole') {
                $schools = SchoolInfo::where('regions_state_id', $stateId)
                    ->where('township_id', $townshipId)
                    ->where('distinct_id', $user->distinct_geo)
                    ->where('school_organization', $org)
                    ->get();
            } else {
                $schools = SchoolInfo::where('regions_state_id', $stateId)
                    ->where('township_id', $townshipId)
                    ->where('school_organization', $org)
                    ->get();
            }

            return response()->json($schools);
        } catch (\Throwable $e) {
            \Log::error('SchoolsByStateTownshipByRole Error: ' . $e->getMessage(), [
                'state_id' => $stateId,
                'township_id' => $townshipId,
                'org' => $org,
                'role' => $role,
            ]);

            return response()->json(['error' => 'Something went wrong'], 500);
        }
    }

    public function addressBySchoolInfoIdByRole(Request $request)
    {
        try {
            $schoolId = $request->query('school_info_id');
            $role = $request->query('role');

            if (!$schoolId) {
                return response()->json(['error' => 'Missing school_info_id'], 400);
            }

            $user = auth()->user();
            if (!$user) {
                return response()->json(['error' => 'User not authenticated'], 401);
            }

            // Role-based restriction
            if ($role === 'TownshipUserRole') {
                $address = SchoolInfo::where('id', $schoolId)
                    ->where('township_id', $user->township_id)
                    ->pluck('address_detail');
            } elseif ($role === 'DistinctUserRole') {
                $address = SchoolInfo::where('id', $schoolId)
                    ->where('distinct_id', $user->distinct_geo)
                    ->pluck('address_detail');
            } else {
                $address = SchoolInfo::where('id', $schoolId)
                    ->pluck('address_detail');
            }

            return response()->json($address);
        } catch (\Throwable $e) {
            \Log::error('AddressBySchoolInfoIdByRole Error: ' . $e->getMessage(), [
                'school_info_id' => $schoolId,
                'role' => $role,
            ]);
            return response()->json(['error' => 'Something went wrong'], 500);
        }
    }

    public function studentExportExcelFile(Request $request)
    {
        $current_session_id = $this->getSchoolCurrentSession();
        $session_year = \App\Helpers\NumberHelper::ConvertNoEngToMm(
            \App\Models\SchoolSession::where('id', $current_session_id)->value('session_name')
        );
        $students = $this->students->exportExcelStudents($request, $current_session_id, 1);
        return Excel::download(new StudentsExport($students, $session_year), 'students.xlsx');
    }

    public function createStudentInactive(Request $request)
    {
        $request->validate([
            'reason' => 'required|string|max:255',
            'inactive_date' => 'nullable|date_format:d/m/Y',
            'student_ids' => 'required'
        ]);
        $inactiveDate = null;
        if ($request->filled('inactive_date')) {
            try {
                $inactiveDate = Carbon::createFromFormat('d/m/Y', $request->inactive_date)->format('Y-m-d');
            } catch (\Exception $e) {
                $inactiveDate = null;
            }
        }
        $studentIds = explode(',', $request->student_ids);
        foreach ($studentIds as $id) {
            $this->students->inactiveStudent($id, [
                'is_inactive' => 1,
                'reason' => $request->reason,
                'inactive_date' => $inactiveDate,
            ]);
        }
        return redirect()->back()->with('success', __('localizationkeys.StudentInactivatedSuccessfully'));
    }
}
