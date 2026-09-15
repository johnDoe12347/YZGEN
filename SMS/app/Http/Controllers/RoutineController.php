<?php

namespace App\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Requests\RoutineStoreRequest;
use App\Models\Routine;
use App\Models\SchoolClass;
use App\Models\Section;
use App\Models\Course;
use Illuminate\Http\Request;
use App\Traits\SchoolSession;
use App\Repositories\RoutineRepository;
use App\Interfaces\SchoolClassInterface;
use App\Interfaces\SchoolSessionInterface;
use App\Repositories\UserRepository;
use App\Repositories\CourseRepository;

class RoutineController extends Controller
{
    use SchoolSession;
    protected $schoolSessionRepository;
    protected $schoolClassRepository;
    protected $userRepository;
    protected $courseRepository;

    public function __construct(SchoolSessionInterface $schoolSessionRepository, UserRepository $userRepository, SchoolClassInterface $schoolClassRepository, CourseRepository $courseRepository)
    {
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->userRepository = $userRepository;
        $this->courseRepository = $courseRepository;
    }
    /**
     * Display a listing of the resource.
     *
     * @return \Illuminate\Http\Response
     */
    public function index(Request $request)
    {
        $class_id = $request->query('class_id', 0);
        $section_id = $request->query('section_id', 0);
        $current_school_session_id = $this->getSchoolCurrentSession();
        $routineRepository = new RoutineRepository();
        $routines = $routineRepository->getAll($class_id, $section_id, $current_school_session_id);
        $routines = $routines->sortBy('weekday')->groupBy('weekday');
        $data = [
            'routines' => $routines
        ];
        return view('routines.show', $data);
    }

    /**
     * Show the form for creating a new resource.
     *
     * @return \Illuminate\Http\Response
     */
    public function create()
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);

        $data = [
            'current_school_session_id' => $current_school_session_id,
            'classes'                   => $school_classes,
        ];

        return view('routines.create', $data);
    }

    /**
     * Store a newly created resource in storage.
     *
     * @param  RoutineStoreRequest  $request
     * @return \Illuminate\Http\Response
     */
    public function store(RoutineStoreRequest $request)
    {
        try {
            $routineRepository = new RoutineRepository();
            $routineRepository->saveRoutine($request->validated());

            return back()->with('status', 'Routines save was successful!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    /**
     * Show the form for editing the specified resource.
     *
     * @param  \App\Models\Routine  $routine
     * @return \Illuminate\Http\Response
     */
    public function edit($id)
    {
        $routine = Routine::findOrFail($id);
        $classes = SchoolClass::all();
        $sections = Section::all();
        $courses = Course::all();
        // You may want to pass additional data for dropdowns, etc.
        return view('routines.edit', compact('routine', 'classes', 'sections', 'courses'));
    }

    /**
     * Update the specified resource in storage.
     *
     * @param  \Illuminate\Http\Request  $request
     * @param  \App\Models\Routine  $routine
     * @return \Illuminate\Http\Response
     */
    public function update(Request $request, $id)
    {
        $routineRepository = new RoutineRepository();
        $routineRepository->updateRoutine($id, $request->all());
        return redirect()->route('routine.list')->with('status', 'Routines updated successfully!');
    }

    /**
     * Remove the specified resource from storage.
     *
     * @param  \App\Models\Routine  $routine
     * @return \Illuminate\Http\Response
     */
    public function destroy($id)
    {
        $routineRepository = new RoutineRepository();
        $routineRepository->deleteRoutine($id);
        return redirect()->route('routine.list')->with('status', 'Routines deleted successfully!');
    }

    /**
     * Display a flat list of all routines with edit/delete actions.
     *
     * @return \Illuminate\Http\Response
     */
    public function list(Request $request)
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        $classId = $request->input('class_id');
        $courseId = $request->input('course_id');

        // Get courses filtered by class if class_id is provided, else all courses
        if ($classId) {
            // You can implement this method in your repository:
            $courses = $this->courseRepository->getByClassId($classId);
        } else {
            $courses = $this->courseRepository->getAll($current_school_session_id);
        }

        $query = Routine::with(['course', 'schoolClass', 'section']);

        if ($classId) {
            $query->where('class_id', $classId);
        }

        if ($courseId && $courseId != 0) {
            $query->where('course_id', $courseId);
        }
        $routines = $query->orderBy('weekday')->orderBy('start')->paginate(10);
        return view('routines.list', compact('routines', 'classes', 'courses'));
    }
    public function view(Request $request)
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        $classId  = $request->query('class_id');
        $courseId = $request->query('course_id');
        if (!$classId || $classId == 0) {
            $classId = $classes->first()->id ?? null;
        }
        // Courses dropdown
        if ($classId && $classId != 0) {
            $courses = $this->courseRepository->getByClassId($classId);
        } else {
            $courses = $this->courseRepository->getAll($current_school_session_id);
        }
        $timesQuery = Routine::select('start', 'end')->distinct()->where('session_id', $current_school_session_id);
        if ($classId && $classId != 0) {
            $timesQuery->where('class_id', $classId);
        }
        if ($courseId && $courseId != 0) {
            $timesQuery->where('course_id', $courseId);
        }
        $times = $timesQuery->orderBy('start')->get()
            ->map(function ($r) {
                return \Carbon\Carbon::parse($r->start)->format('h:i A') . '-' .
                    \Carbon\Carbon::parse($r->end)->format('h:i A');
            })->toArray();

        // Lunch Break
        $breakTime = '11:00 AM-12:00 PM';
        if (!in_array($breakTime, $times)) {
            $times[] = $breakTime;
        }
        usort($times, function ($a, $b) {
            return strtotime(explode('-', $a)[0]) <=> strtotime(explode('-', $b)[0]);
        });

        $routinesQuery = Routine::with(['course', 'teacher', 'schoolClass', 'section'])
            ->where('session_id', $current_school_session_id);
        if ($classId && $classId != 0) {
            $routinesQuery->where('class_id', $classId);
        }
        if ($courseId && $courseId != 0) {
            $routinesQuery->where('course_id', $courseId);
        }
        $routines = $routinesQuery->get()->groupBy('weekday');
        $days = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday'];

        $weekMap = [
            1 => 'Monday',
            2 => 'Tuesday',
            3 => 'Wednesday',
            4 => 'Thursday',
            5 => 'Friday',
        ];
        $timetable = [];
        // Init empty grid
        foreach ($days as $day) {
            foreach ($times as $time) {
                $timetable[$day][$time] = null;
            }
        }
        // Fill timetable
        foreach ($routines as $weekday => $dayRoutines) {
            $day = $weekMap[$weekday] ?? null;
            if (!$day) continue;

            foreach ($dayRoutines as $routine) {
                foreach ($times as $slot) {
                    [$slotStart, $slotEnd] = explode('-', $slot);
                    if (
                        strtotime($routine->start) <= strtotime($slotStart) &&
                        strtotime($routine->end) >= strtotime($slotEnd)
                    ) {
                        $timetable[$day][$slot] = $routine;
                    }
                }
            }
        }
        return view('routines.view', compact('classes', 'courses', 'times', 'timetable'));
    }

    public function listByClassId(Request $request)
    {
        $routines = \App\Models\Routine::with(['course', 'schoolClass', 'section'])
            ->when($request->class_id, fn($q) => $q->where('class_id', $request->class_id))
            ->when($request->section_id, fn($q) => $q->where('section_id', $request->section_id))
            ->orderBy('weekday')
            ->orderBy('start')
            ->get();
        return view('routines.list', compact('routines'));
    }
}
