<?php
namespace App\Http\Controllers;
use App\Interfaces\TeacherFeesPaymentInterface;
use App\Interfaces\UserInterface;
use App\Models\SchoolClass;
use App\Models\User;
use Illuminate\Http\Request;

class TeacherFeesPaymentController extends Controller
{
    protected $teacherFeePaymentRepo;
    protected $userRepository;

    public function __construct(TeacherFeesPaymentInterface $teacherFeePaymentRepo,UserInterface $userRepository)
    {
        $this->teacherFeePaymentRepo = $teacherFeePaymentRepo;
        $this->userRepository = $userRepository;
    }

    public function create()
    {
        $teachers = $this->userRepository->getAllTeachers();
        $classes = SchoolClass::all();
        return view('teacherfeespayment.create', compact('teachers', 'classes'));
    }

    public function store(Request $request)
    {
        $validated = $request->validate([
            'teacher_id' => 'required|exists:users,id',
            'class_id' => 'nullable|exists:school_classes,id',
            'amount' => 'required|numeric',
            'payment_for' => 'required|string|max:255',
            'payment_date' => 'required|date',
            'payment_method' => 'nullable|string|max:255',
            'remarks' => 'nullable|string',
            'fees_status' => 'required|string|max:255',
        ]);

        $this->teacherFeePaymentRepo->store($validated);

        return redirect()->back()->with('success', 'Teacher payment recorded successfully.');
    }

public function index(Request $request)
    {
        $month = $request->get('month');
        $all = $request->get('all');       
    if(!empty ($all)) {//from left-menu select
        $payments = $this->teacherFeePaymentRepo->getAll();
    }elseif ($month == null ) {//from dashboard current month
                # getcurrent month
                $month = date('m');
                $payments = $this->teacherFeePaymentRepo->getAllPaidTeacher($month);
            }
    elseif (!empty($month)) {//from dashboard selected month
        $payments = $this->teacherFeePaymentRepo->getAllPaidTeacher($month);
    } 
    $totalAmount = $payments->sum('amount');
        return view('teacherfeespayment.list', compact('payments', 'month','totalAmount'));
    }


public function edit($id)
{
    $payment = $this->teacherFeePaymentRepo->findById($id);
    $teachers = $this->userRepository->getAllTeachers();
    $classes = \App\Models\SchoolClass::all();

    return view('teacherfeespayment.edit', compact('payment', 'teachers', 'classes'));
}

public function update(Request $request, $id)
{
    $validated = $request->validate([
        'teacher_id' => 'required|exists:users,id',
        'class_id' => 'nullable|exists:school_classes,id',
        'amount' => 'required|numeric',
        'payment_for' => 'required|string|max:255',
        'payment_date' => 'required|date',
        'payment_method' => 'nullable|string|max:255',
        'remarks' => 'nullable|string',
        'fees_status' => 'required|string|max:255',
    ]);

    $this->teacherFeePaymentRepo->update($validated, $id);

    return redirect()->route('teacherfeespayment.list')->with('success', 'Payment updated.');
}

public function destroy($id)
{
    $this->teacherFeePaymentRepo->delete($id);
    return redirect()->route('teacherfeespayment.list')->with('success', 'Payment deleted.');
}

public function unpaidTeacher(Request $request)
{
    $month = $request->get('month');
    if ($month == null) {
            # getcurrent month
            $month = date('m');
        }

    $unpaidTeachers = User::with('assignedTeachers.schoolClass','assignedTeachers.courses')
    ->where('role', 'teacher')
    ->whereDoesntHave('teacherFeesPayments', function ($query) use ($month) {
        if (!empty($month)) {
            $query->whereMonth('payment_date', $month);
        }
    })
    ->get();

    return view('teacherfeespayment.unpaid', compact('unpaidTeachers', 'month'));
}

}
