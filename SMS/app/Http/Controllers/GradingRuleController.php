<?php

namespace App\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Models\GradingRule;
use Illuminate\Http\Request;
use App\Repositories\GradingRuleRepository;
use App\Traits\SchoolSession;
use App\Repositories\SchoolClassRepository;
use App\Repositories\CourseRepository;
use App\Models\Course;

class GradingRuleController extends Controller
{
    use SchoolSession;
    protected $gradingRuleRepository;
    protected $schoolClassRepository;
    protected $courseRepository;

    public function __construct(GradingRuleRepository $gradingRuleRepository, SchoolClassRepository $schoolClassRepository, CourseRepository $courseRepository)
    {
        $this->gradingRuleRepository = $gradingRuleRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->courseRepository = $courseRepository;
    }

    /**
     * Display a listing of the resource.
     *
     * @return \Illuminate\Http\Response
     */
    public function index(Request $request)
    {
        $current_school_session_id = $this->getSchoolCurrentSession();

        $school_classes = $this->schoolClassRepository->getClassesWithSections($current_school_session_id);

        $courses = $this->courseRepository->getAll($current_school_session_id);

        $filters = [
            'class_id' => $request->input('class_id', 0),
            'course_id' => $request->input('course_id', 0)
        ];

        $gradingRules = $this->gradingRuleRepository->getAll($current_school_session_id, $filters);

        return view('gradingrules.index', compact('gradingRules', 'school_classes', 'courses'));
    }

    /**
     * Show the form for creating a new resource.
     *
     * @return \Illuminate\Http\Response
     */
    public function create()
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $school_classes = $this->schoolClassRepository->getClassesWithSections($current_school_session_id);
        $courses = $this->courseRepository->getAll($current_school_session_id);
        return view('gradingrules.create', compact('school_classes', 'courses'));
    }
    public function getCoursesAndRulesByClass(Request $request)
    {
        $request->validate([
            'class_id' => 'required|integer',
        ]);

        $sessionId = $this->getSchoolCurrentSession();
        $classId = $request->class_id;

        // Get courses belonging to the class
        $courses = Course::where('class_id', $classId)->get();

        // Get existing rules for this class and session
        $existingRules = GradingRule::where('class_id', $classId)
            ->where('session_id', $sessionId)
            ->get();

        return response()->json([
            'courses' => $courses,
            'existing_rules' => $existingRules
        ]);
    }
    /**
     * Store a newly created resource in storage.
     *
     * @param  \Illuminate\Http\Request  $request
     * @return \Illuminate\Http\Response
     */
   public function store(Request $request)
{
    $request->validate([
        'class_id' => 'required|integer|exists:school_classes,id',
        'grades' => 'required|array|min:1',
        'grades.*.id' => 'nullable|integer|exists:grading_rules,id',
        'grades.*.course_id' => 'required|integer|exists:courses,id',
        'grades.*.min_mark' => 'required|numeric|min:0',
        'grades.*.max_mark' => 'required|numeric|gte:grades.*.min_mark',
        'grades.*.grade' => 'required|string|max:5',
    ]);

    $session_id = $this->getSchoolCurrentSession();
    $alreadyExists = [];
    $checkedPairs = [];

    // Step 1: Check for duplicates within the current form submission & DB
    foreach ($request->grades as $grade) {
        $courseAndGrade = $grade['course_id'] . '-' . strtoupper($grade['grade']);

        // Check duplicate within the form submission itself
        if (in_array($courseAndGrade, $checkedPairs)) {
            $courseName = \App\Models\Course::find($grade['course_id'])->course_name ?? 'Unknown';
            return redirect()->back()
                ->with('error', "Duplicate grade '{$grade['grade']}' for course '{$courseName}' in the form.")
                ->withInput();
        }
        $checkedPairs[] = $courseAndGrade;

        // Check duplicate in DB (excluding the rule currently being edited)
        $ruleId = $grade['id'] ?? null;
        if ($this->gradingRuleRepository->existsForClassCourseSessionExcludingId(
            $request->class_id,
            $grade['course_id'],
            $session_id,
            $grade['grade'],
            $ruleId
        )) {
            $courseName = \App\Models\Course::find($grade['course_id'])->course_name ?? 'Unknown';
            $alreadyExists[] = "course '{$courseName}' with grade '{$grade['grade']}'";
        }
    }

    if (!empty($alreadyExists)) {
        return redirect()->back()
            ->with('error', "Grading rules already exist for: " . implode(', ', $alreadyExists))
            ->withInput();
    }

    // Step 2: Sync records (Upsert & delete removed rows)
    \DB::transaction(function () use ($request, $session_id) {
        $submittedIds = [];

        foreach ($request->grades as $grade) {
            $rule = \App\Models\GradingRule::updateOrCreate(
                [
                    // Primary search keys
                    'id' => $grade['id'] ?? null,
                ],
                [
                    'class_id'   => $request->class_id,
                    'course_id'  => $grade['course_id'],
                    'session_id' => $session_id,
                    'min_mark'   => $grade['min_mark'],
                    'max_mark'   => $grade['max_mark'],
                    'grade'      => strtoupper($grade['grade']),
                ]
            );

            $submittedIds[] = $rule->id;
        }

        // Optional: Remove DB records for this class & session that were removed from the UI
        \App\Models\GradingRule::where('class_id', $request->class_id)
            ->where('session_id', $session_id)
            ->whereNotIn('id', $submittedIds)
            ->delete();
    });

    return redirect()->route('grading-rules.index')
        ->with('success', 'Grading rules saved successfully.');
}

    public function destroy($id)
    {
        try {
            $deleted = $this->gradingRuleRepository->delete($id);

            if (!$deleted) {
                return redirect()->route('grading-rules.index')->with('error', 'Grading rule not found.');
            }

            return redirect()->route('grading-rules.index')->with('success', 'Grading rule deleted successfully.');
        } catch (\Exception $e) {
            return redirect()->route('grading-rules.index')->with('error', 'Failed to delete grading rule: ' . $e->getMessage());
        }
    }

    public function edit($id)
    {
        $gradingRule = GradingRule::findOrFail($id);
        $current_school_session_id = $this->getSchoolCurrentSession();
        $school_classes = $this->schoolClassRepository->getClassesWithSections($current_school_session_id);
        $courses = Course::where('class_id', $gradingRule->class_id)->get();
        return view('gradingrules.edit', compact('gradingRule', 'school_classes', 'courses'));
    }

    public function update(Request $request, $id)
    {
        $request->validate([
            'class_id' => 'required|integer|exists:school_classes,id',
            'course_id' => 'required|integer|exists:courses,id',
            'min_mark' => 'required|numeric|min:0',
            'max_mark' => 'required|numeric|gte:min_mark',
            'grade' => 'required|string|max:5',
        ]);

        $gradingRule = $this->gradingRuleRepository->find($id);
        if (!$gradingRule) {
            return redirect()->back()->with('error', 'Grading rule not found.');
        }

        $session_id = $this->getSchoolCurrentSession();

        // Check duplicate **excluding current record**
        $exists = $this->gradingRuleRepository->existsForClassCourseSession(
            $request->class_id,
            $request->course_id,
            $session_id,
            strtoupper($request->grade),
            $excludeId = $id  // Pass the current ID to exclude
        );

        if ($exists) {
            $courseName = Course::find($request->course_id)->course_name ?? 'Unknown';
            return redirect()->back()
                ->with('error', "Grading rule for course '{$courseName}' with grade '{$request->grade}' already exists.");
        }

        try {
            $this->gradingRuleRepository->update($id, [
                'class_id' => $request->class_id,
                'course_id' => $request->course_id,
                'min_mark' => $request->min_mark,
                'max_mark' => $request->max_mark,
                'grade' => strtoupper($request->grade),
            ]);

            return redirect()->route('grading-rules.index')
                ->with('success', 'Grading rule updated successfully.');
        } catch (\Exception $e) {
            return redirect()->back()->with('error', 'Failed to update grading rule: ' . $e->getMessage());
        }
    }
}
