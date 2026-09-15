<?php

namespace App\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\Request;
use App\Http\Requests\SchoolFeesPaymentRequest;
use Illuminate\Support\Facades\Auth;
use App\Models\User;
use App\Traits\SchoolSession;
use App\Interfaces\SchoolFeesPaymentInterface;
use App\Interfaces\UserInterface;
use App\Interfaces\SectionInterface;
use App\Interfaces\SchoolClassInterface;
use App\Interfaces\SchoolSessionInterface;
use Illuminate\Support\Facades\DB;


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
        $current_school_session_id = $this->getSchoolCurrentSession();
        $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        $classIds = collect($school_classes)->pluck('id')->toArray();

        $month = $request->get('month'); // e.g., from dashboard/month dropdown
        $all = $request->get('all');     // e.g., from left-menu or "All Months" selection
        $class_id = $request->get('class_id');
        // Fetch all payments (could be a query builder or collection)
        $query = $this->feesPaymentRepo->all();

        // If "all" is selected (from menu)
        if (!empty($all)) {
            // All months mode
            if ($query instanceof \Illuminate\Support\Collection) {
                $filtered = $query->whereIn('class_id', $classIds);
                if (!empty($class_id)) {
                    $filtered = $filtered->where('class_id', $class_id);
                }
                $payments = $filtered;
            } else {
                $query->whereIn('class_id', $classIds);
                if (!empty($class_id)) {
                    $query->where('class_id', $class_id);
                }
                $payments = $query->get();
            }
        } else {
            // Specific month mode
            if ($month) { // Only filter by month if selected
                $month = str_pad($month, 2, '0', STR_PAD_LEFT);
            }

            if ($query instanceof \Illuminate\Support\Collection) {
                $filtered = $query->whereIn('class_id', $classIds);
                if (!empty($class_id)) {
                    $filtered = $filtered->where('class_id', $class_id);
                }
                if (!empty($month)) {
                    $filtered = $filtered->filter(function ($payment) use ($month) {
                        return \Carbon\Carbon::parse($payment->payment_date)->format('m') === $month;
                    });
                }
                $payments = $filtered;
            } else {
                $query->whereIn('class_id', $classIds);
                if (!empty($class_id)) {
                    $query->where('class_id', $class_id);
                }
                if (!empty($month)) {
                    $query->whereMonth('payment_date', (int) $month);
                }
                $payments = $query->get();
            }
        }
        $payments = $query->paginate(10);
        $totalAmount = $payments->sum('amount');
        return view('schoolfeespayment.index', compact('payments', 'school_classes', 'month', 'class_id', 'totalAmount'));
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

            $students = \App\Models\Promotion::with('student')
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

            $students = \App\Models\Promotion::with('student')
                ->where('session_id', $current_school_session_id)
                ->where('class_id', $class_id)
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


    public function store(SchoolFeesPaymentRequest $request)
    {
        try {
            $imageUrl = "";
            $data = $request->validated();
            if ($request->hasFile('event_image_url')) {
                $file = $request->file('event_image_url');
                $ext = $file->getClientOriginalExtension();
                $image = uniqid() . '.' . $ext;
                $imageUrl = '/public/upload/schoolfeespayment/' . $image;
                $data['event_image_url'] = $imageUrl;
            }
            if (!isset($data['fees_status'])) {
                $data['fees_status'] = 'pending';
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
                '1timeallcompletepayment',
                '1stpayment',
                '2ndpayment',
                '3rdpayment',
                'unpaid',
                'paymentwithoverdue',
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

            // Default fallback values
            $data['fees_status'] = $data['fees_status'] ?? 'pending';
            $data['section_id'] = $data['section_id'] ?? null;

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
}
