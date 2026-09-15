<?php

namespace App\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\Request;
use App\Http\Requests\SchoolFeesPaymentRequest;
use App\Models\User;
use App\Models\SchoolClass;
use App\Models\Promotion;
use App\Traits\SchoolSession;
use App\Interfaces\SchoolFeesPaymentInterface;
use App\Interfaces\UserInterface;
use App\Interfaces\SectionInterface;
use App\Interfaces\SchoolClassInterface;
use App\Interfaces\SchoolSessionInterface;
use Carbon\Carbon;
use App\Models\SchoolFeesPayment;
use Illuminate\Support\Facades\Auth;


class SchoolFeesPaymentController extends Controller
{
    use SchoolSession;
    protected $userRepository;
    protected $schoolSessionRepository;
    protected $schoolClassRepository;
    protected $schoolSectionRepository;
    protected $feesPaymentRepo;

    public function __construct(SchoolFeesPaymentInterface $feesPaymentRepo, UserInterface $userRepository, SchoolSessionInterface $schoolSessionRepository, SchoolClassInterface $schoolClassRepository, SectionInterface $schoolSectionRepository)
    {
        $this->feesPaymentRepo = $feesPaymentRepo;
        $this->userRepository = $userRepository;
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->schoolSectionRepository = $schoolSectionRepository;
    }
    public function index(Request $request)
    {
        $user = Auth::user();
        $role = $user->role;
        $userId = $user->id;

        $month = $request->get('month');
        $all = $request->get('all');
        $class_id = $request->get('class_id');

        $current_school_session_id = $this->getSchoolCurrentSession();
        $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        $classIds = collect($school_classes)->pluck('id')->toArray();

        $query = $this->feesPaymentRepo->all();

        if ($role === 'Student') {
            $query = $query->where('student_id', $userId);
        } else {
            $query = $query->whereIn('class_id', $classIds);

            if (!empty($class_id)) {
                $query = $query->where('class_id', $class_id);
            }
        }

        if (empty($all)) {
            if (!empty($month)) {
                $month = str_pad($month, 2, '0', STR_PAD_LEFT);

                if ($query instanceof \Illuminate\Support\Collection) {
                    $query = $query->filter(function ($payment) use ($month) {
                        return \Carbon\Carbon::parse($payment->payment_date)->format('m') === $month;
                    });
                } else {
                    $query = $query->whereMonth('payment_date', (int)$month);
                }
            }
        }

        if ($query instanceof \Illuminate\Support\Collection) {
            $payments = new \Illuminate\Pagination\LengthAwarePaginator(
                $query->forPage(request()->page ?? 1, 10),
                $query->count(),
                10,
                request()->page ?? 1
            );
        } else {
            $payments = $query->paginate(10);
        }

        $totalAmount = $payments->sum('amount');

        return view('schoolfeespayment.index', compact(
            'payments',
            'school_classes',
            'month',
            'class_id',
            'totalAmount'
        ));
    }

    public function unpaidStudents(Request $request)
    {
        $month = $request->get('month');
        if ($month == null) {
            # getcurrent month
            $month = date('m');
        }
        $unpaidStudents = User::with(['promotion.schoolClass'])
            ->where('role', 'student')
            ->where('is_inactive', 0)
            ->whereDoesntHave('schoolFeesPayments', function ($query) use ($month) {
                if (!empty($month)) {
                    $query->whereMonth('payment_date', $month);
                }
            })->get();
        return view('schoolfeespayment.unpaid', compact('unpaidStudents', 'month'));
    }

    public function create(Request $request)
    {
        try {
            $class_id = $request->query('class_id');
            $current_school_session_id = $this->getSchoolCurrentSession();
            $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
            if (!$current_school_session_id) {
                return response()->json([
                    'success' => false,
                    'error' => 'School session not found'
                ], 500);
            }

            $students = Promotion::with('student')
                ->where('session_id', $current_school_session_id)
                ->where('class_id', $class_id)
                ->get();

            $data = [
                'school_classes'    => $school_classes,
                'students' => $students,
            ];
            // Students will be loaded via AJAX, so no need to fetch here
            return view('schoolfeespayment.create', $data);
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    // In SchoolFeesPaymentController or a suitable controller
    public function getStudentsByClass($class_id)
    {
        try {
            $current_school_session_id = $this->getSchoolCurrentSession();

            $students =Promotion::with('student')
                ->where('session_id', $current_school_session_id)
                ->where('class_id', $class_id)
                ->whereHas('student', function ($q) {
                    $q->where('is_inactive', 0);
                })
                ->get()
                ->pluck('student'); // only return the student data

            return response()->json([
                'success' => true,
                'students' => $students
            ]);
        } catch (\Exception $e) {
            return response()->json([
                'success' => false,
                'error' => $e->getMessage()
            ], 500);
        }
    }

     // Get fees for a student
    public function getStudentFees(User $student)
    {
        try {
            $current_session_id = $this->getSchoolCurrentSession();
            // Get the student's promotion for current session
            $promotion = Promotion::where('student_id', $student->id)
                ->where('session_id', $current_session_id)
                ->first();
            $class = SchoolClass::find($promotion->class_id);
            // Compute fees
            $classFees  = $class->class_fees ?? 0;
            $ferryFees  = $student->is_take_ferry == 1 ? $class->ferry_take_fees : 0;
            $hostelFees = $student->is_stay_hostel == 1 ? $class->hostel_stay_fees : 0;
            return response()->json([
                'class_fees'  => $classFees,
                'ferry_fees'  => $ferryFees,
                'hostel_fees' => $hostelFees,
                'total'       => $classFees + $ferryFees + $hostelFees
            ]);

        } catch (\Exception $e) {
            return response()->json(['error' => 'Failed to fetch student fees'], 500);
        }
    }

    public function store(SchoolFeesPaymentRequest $request)
    {
        try {
            $imageUrl = "";
            $data = $request->validated();
            $class = SchoolClass::findOrFail($request->class_id);
            $student = User::findOrFail($request->student_id);
            // Get section id from section table by class_id
            $section = $this->schoolSectionRepository->getAllByClassId($request->class_id)->first();
            $data['section_id'] = $section ? $section->id : 0;
            $classFees  = $class->class_fees ?? 0;
            $ferryFees  = ($student->is_take_ferry ?? 0) ? ($class->ferry_take_fees ?? 0) : 0;
            $hostelFees = ($student->is_stay_hostel ?? 0) ? ($class->hostel_stay_fees ?? 0) : 0;
            $total = $classFees + $ferryFees + $hostelFees;
            $data['amount'] = $total; 
            $data['ferry_take_fees'] = $ferryFees;
            $data['hostel_stay_fees'] = $hostelFees;
            if ($request->hasFile('event_image_url')) {
                $file = $request->file('event_image_url');
                $ext = $file->getClientOriginalExtension();
                $image = uniqid() . '.' . $ext;
                $imageUrl = '/public/upload/schoolfeespayment/' . $image;
                $file->move(public_path() . '/upload/schoolfeespayment/', $image);
                $data['event_image_url'] = $imageUrl;
            }
            if (!isset($data['fees_status'])) {
                $data['fees_status'] = 'pending';
            }
            if (isset($data['payment_date'])) {
            $data['payment_date'] = Carbon::createFromFormat('d/m/Y', $data['payment_date'])->format('Y-m-d');
            }
            $this->feesPaymentRepo->create($data);

            return redirect()->route('schoolfeespayment.index')->with('status', 'Payment recorded successfully!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage())->withInput();
        }
    }
    
    public function show($id)
    {
        try {
            $payment = $this->feesPaymentRepo->find($id);
            // $this->authorize('view', $payment);
            return view('schoolfeespayment.show', compact('payment'));
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    public function edit($id)
    {
        try {
            $paymentMethods = ['Cash', 'Bank Transfer', 'KPay', 'CBPay', 'AYApay'];
            $feesStatuses = [
                'paid',
                'unpaid'
            ];

            $payment = $this->feesPaymentRepo->find($id); // or SchoolFeesPayment::findOrFail($id);
            $current_school_session_id = $this->getSchoolCurrentSession();


            if (!$current_school_session_id) {
                return response()->json([
                    'success' => false,
                    'error' => 'School session not found'
                ], 500);
            }

            $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);

            $students = \App\Models\Promotion::with('student')
                ->where('session_id', $current_school_session_id)
                ->where('class_id', $payment->class_id)
                ->get();

            $data = [
                'school_classes' => $school_classes,
                'students'       => $students,
                'payment'        => $payment,
                'paymentMethods' => $paymentMethods,
                'feesStatuses' => $feesStatuses,
                'ferryFees' => $payment->ferry_take_fees,
                'hostelFees' => $payment->hostel_stay_fees,
            ];

            return view('schoolfeespayment.edit', $data);
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    public function update(SchoolFeesPaymentRequest $request, $id)
    {
        try {
            $data = $request->validated();
            $payment = $this->feesPaymentRepo->find($id); // Fetch existing record

            // Handle image upload
            if ($request->hasFile('event_image_url')) {
                $file = $request->file('event_image_url');
                $ext = $file->getClientOriginalExtension();
                $image = uniqid() . '.' . $ext;
                $imageUrl = '/public/upload/schoolfeespayment/' . $image;
                $file->move(public_path('upload/schoolfeespayment'), $image);
                $data['event_image_url'] = $imageUrl;
            } else {
                // Keep old image if not updating
                $data['event_image_url'] = $payment->event_image_url;
            }
            // Get section id from section table by class_id
            $section = $this->schoolSectionRepository->getAllByClassId($request->class_id)->first();
            $data['section_id'] = $section ? $section->id : 0;
            // Default fallback values
            $data['fees_status'] = $data['fees_status'] ?? 'pending';
            $data['section_id'] = $data['section_id'] ?? null;
            $data['payment_date'] = Carbon::createFromFormat('d/m/Y', $data['payment_date'])->format('Y-m-d');

            // Save
            $this->feesPaymentRepo->update($id, $data);

            return redirect()->route('schoolfeespayment.index')->with('status', 'Payment updated successfully!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage())->withInput();
        }
    }




    public function destroy($id)
    {
        try {
            $this->feesPaymentRepo->delete($id);
            return redirect()->route('schoolfeespayment.index')->with('status', 'Payment deleted successfully!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    public function printSchoolFeesPayment($id)
    {
        $payment = SchoolFeesPayment::with('student')->findOrFail($id);

        return view('schoolfeespayment.print-schoolfeespayment', compact('payment'));
    }
}
