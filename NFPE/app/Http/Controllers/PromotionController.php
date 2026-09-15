<?php

namespace App\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Models\Student;
use Illuminate\Http\Request;
use App\Traits\SchoolSession;
use App\Repositories\PromotionRepository;
use App\Interfaces\SchoolSessionInterface;
use App\Models\Promotion;
use App\Models\Students;

class PromotionController extends Controller
{
    use SchoolSession;
    protected $schoolSessionRepository;
    protected $promotionRepository;

    public function __construct(
        SchoolSessionInterface $schoolSessionRepository,
        PromotionRepository $promotionRepository
    ) {
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->promotionRepository = $promotionRepository;
    }
    /**
     * Show students from previous session
     */
    public function create(Request $request)
    {
        $level = $request->query('level');
        if (!$level) {
            return back()->withError('Level not specified.');
        }
        $previousSession = $this->schoolSessionRepository->getPreviousSession();
        if (!$previousSession) {
            return back()->withError('No previous session found.');
        }
        // Get all distinct levels from previous session for the select dropdown
        $levels = Students::where('session_id', $previousSession['id'])
            ->distinct()
            ->pluck('level')
            ->map(fn($l) => ['name' => $l]) // convert to array so Blade can use $level['name']
            ->toArray();
        // Get students for the currently selected level
        $students = Students::where('session_id', $previousSession['id'])
            ->where('level', $level)
            ->whereNotIn('id', function ($query) use ($previousSession) {
                $query->select('student_id')
                    ->from('promotions')
                    ->where('session_id', $this->schoolSessionRepository->getLatestSession()->id);
            }) // Exclude already promoted students
            ->paginate(10)
            ->appends(['level' => $level]); // Keep level in query params for pagination links
        return view('promotions.promote', [
            'students' => $students,
            'level'    => $level,
            'levels'   => $levels,
        ]);
    }

    public function index()
    {
        $previousSession = $this->schoolSessionRepository->getPreviousSession();
        $currentSession  = $this->schoolSessionRepository->getLatestSession();
        if (!$previousSession) {
            return back()->withError('No previous session found.');
        }
        $levels = [];
        // Get all distinct levels from previous session
        $levelNames = Students::where('session_id', $previousSession->id)
            ->distinct()
            ->pluck('level');
        foreach ($levelNames as $levelName) {
            // Get all student IDs in this level for previous session
            $studentIds = Students::where('session_id', $previousSession->id)
                ->where('level', $levelName)
                ->pluck('id');
            // Count students in that level
            $studentsCount = $studentIds->count();
            // Count how many of these students have already been promoted in current session
            $promotedCount = Promotion::where('session_id', $currentSession->id)
                ->whereIn('student_id', $studentIds)
                ->count();
            // Mark as promoted ONLY if all students are promoted
            $alreadyPromoted = $promotedCount === $studentsCount;
            $levels[] = [
                'name'     => $levelName,
                'count'    => $studentsCount,
                'promoted' => $alreadyPromoted
            ];
        }
        return view('promotions.index', compact('levels'));
    }
    /**
     * 
     * Store Promotion
     */
    public function store(Request $request)
    {
        $latestSession = $this->schoolSessionRepository->getLatestSession();
        try {
            foreach ($request->level as $studentId => $newLevel) {
                $this->promotionRepository->promoteStudent(
                    $studentId,
                    $newLevel,
                    $latestSession->id
                );
            }
            return back()->with('status', 'Students promoted successfully!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }
    public function bulkPromote(Request $request)
    {
        $request->validate([
            'student_ids' => 'required|array',
            'new_level'   => 'required|string',
        ]);
        $studentIds = $request->student_ids;
        $newLevel   = $request->new_level;
        $currentSessionId = session('browse_session_id') ?? $this->schoolSessionRepository->getLatestSession()->id;
        foreach ($studentIds as $studentId) {
            Promotion::updateOrCreate(
                [
                    'student_id' => $studentId,
                    'session_id' => $currentSessionId,
                ],
                [
                    'level'      => $newLevel,
                ]
            );
        }
        return redirect()->route('promotions.list')->with('status', 'Students promoted successfully.');
    }
}
