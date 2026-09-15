<?php

namespace App\Http\Controllers;

use App\Interfaces\TeacherFeesPaymentInterface;
use App\Interfaces\UserInterface;
use App\Models\SchoolClass;
use App\Models\User;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Auth;
use App\Http\Requests\TeacherFeesPaymentRequest;

class TeacherFeesPaymentController extends Controller
{
    protected $teacherFeePaymentRepo;
    protected $userRepository;

    public function __construct(TeacherFeesPaymentInterface $teacherFeePaymentRepo, UserInterface $userRepository)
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

    public function store(TeacherFeesPaymentRequest $request)
    {
        try {
            $imageUrl = "";
            $data = $request->validated();
            $teacher = User::findOrFail($request->teacher_id);

            if (!empty($request->class_id)) {
                $class = SchoolClass::findOrFail($request->class_id);
            }

            // Default fees status
            if (!isset($data['fees_status'])) {
                $data['fees_status'] = 'pending';
            }

            if ($request->hasFile('received_img_url')) {
                $file = $request->file('received_img_url');
                $ext = $file->getClientOriginalExtension();
                $image = uniqid() . '.' . $ext;
                $imageUrl = '/public/upload/teacherfeespayment/' . $image;
                $file->move(public_path() . '/upload/teacherfeespayment/', $image);
                $data['received_img_url'] = $imageUrl;
            }
            $this->teacherFeePaymentRepo->store($data);
            return redirect()->back()->with('success', 'Teacher payment recorded successfully.');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage())->withInput();
        }
    }
    public function index(Request $request)
    {
        $user = Auth::user();
        $role = $user->role;
        $userId = $user->id;

        $month = $request->input('month');
        $all = $request->get('all');

        if ($role === 'Teacher') {
                $payments = $this->teacherFeePaymentRepo->getByTeacherId($userId, $month);
        } else {
            if (!empty($all)) {
                $payments = $this->teacherFeePaymentRepo->getAll();
            } elseif (!empty($month)) {
                $payments = $this->teacherFeePaymentRepo->getAllPaidTeacher($month);
            } else {
                $payments = $this->teacherFeePaymentRepo->getAll();
            }
        }

        $totalAmount = $payments->sum('amount');

        return view('teacherfeespayment.list', compact('payments', 'month', 'totalAmount'));
    }

    public function show($id)
    {
        $payment = $this->teacherFeePaymentRepo->findById($id);
        return view('teacherfeespayment.show', compact('payment'));
    }


    public function edit($id)
    {
        $payment = $this->teacherFeePaymentRepo->findById($id);
        $teachers = $this->userRepository->getAllTeachers();
        $classes = \App\Models\SchoolClass::all();

        return view('teacherfeespayment.edit', compact('payment', 'teachers', 'classes'));
    }

    public function update(TeacherFeesPaymentRequest $request, $id)
    {
        try {
            $data = $request->validated();
            $payment = $this->teacherFeePaymentRepo->findById($id);
            if ($request->hasFile('received_img_url')) {
                $file = $request->file('received_img_url');
                $ext = $file->getClientOriginalExtension();
                $image = uniqid() . '.' . $ext;

                $file->move(public_path('upload/teacherfeespayment'), $image);

                $data['received_img_url'] = '/public/upload/teacherfeespayment/' . $image;
            } else {
                $data['received_img_url'] = $payment->received_img_url;
            }
            $data['payment_status'] = $data['payment_status'] ?? 'pending';

            if (!empty($data['payment_date'])) {
                $data['payment_date'] = \Carbon\Carbon::createFromFormat('d/m/Y', $data['payment_date'])->format('Y-m-d');
            }
            $this->teacherFeePaymentRepo->update($data, $id);

            return redirect()->route('teacherfeespayment.list')->with('success', 'Payment updated successfully!');

        } catch (\Exception $e) {
            return back()
                ->withError($e->getMessage())
                ->withInput();
        }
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

        $unpaidTeachers = User::with('assignedTeachers.schoolClass', 'assignedTeachers.courses')
            ->where('role', 'teacher')
            ->whereDoesntHave('teacherFeesPayments', function ($query) use ($month) {
                if (!empty($month)) {
                    $query->whereMonth('payment_date', $month);
                }
            })
            ->get();

        return view('teacherfeespayment.unpaid', compact('unpaidTeachers', 'month'));
    }

    public function printTeacherFeesPayment($id)
    {
            $payment = $this->teacherFeePaymentRepo->findById($id);
            return view('teacherfeespayment.print-teacherfeespayment', compact('payment'));
    }
}
