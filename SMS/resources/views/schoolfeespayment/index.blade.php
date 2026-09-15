@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')
            <div class="col mt-3">
                <!-- Page Header -->
                <h5 class="mb-3 fw-bold font-size-custom">
                    @if(auth()->user()->role == 'Admin' || auth()->user()->role == 'SysAdmin')
                        @lang('localizationkeys.AllSchoolFeesPayments')
                    @else
                        @lang('localizationkeys.SchoolFeesPayment')
                    @endif
                </h5>
                   @if (session()->has('status'))
                            <div class="alert alert-success alert-dismissible fade show" role="alert">
                                {{ session('status') }}
                                <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                            </div>
                        @endif
                <!-- Filter Section -->
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                 
                    <div class="mb-3 rounded">
                        <form method="GET" action="{{ route('schoolfeespayment.index') }}">
                            <div class="row g-2">

                                @if(auth()->user()->role == 'Admin' || auth()->user()->role == 'SysAdmin')
                                    <!-- CLASS SELECT -->
                                    <div class="col-md-3">
                                        <select name="class_id" class="form-select" onchange="this.form.submit()">
                                            <option value="">@lang('localizationkeys.AllClasses')</option>
                                            @foreach($school_classes as $class)
                                                <option value="{{ $class->id }}" {{ request('class_id') == $class->id ? 'selected' : '' }}>
                                                    {{ $class->class_name }}
                                                </option>
                                            @endforeach
                                        </select>
                                    </div>

                                    <!-- MONTH SELECT (normal position) -->
                                    <div class="col-md-3">
                                @else
                                    <!-- MONTH SELECT moves left -->
                                    <div class="col-md-3">
                                @endif

                                        <select name="month" class="form-select" onchange="this.form.submit()">
                                            <option value="">@lang('localizationkeys.SelectMonth')</option>
                                            @for ($m = 1; $m <= 12; $m++)
                                                @php $value = str_pad($m, 2, '0', STR_PAD_LEFT); @endphp
                                                <option value="{{ $value }}" {{ request('month') == $value ? 'selected' : '' }}>
                                                    {{ date('F', mktime(0, 0, 0, $m, 1)) }}
                                                </option>
                                            @endfor
                                        </select>
                                    </div>

                                <!-- BUTTON -->
                                <div class="col d-flex justify-content-end align-items-center">
                                    @if(auth()->user()->role == 'Admin' || auth()->user()->role == 'SysAdmin')
                                    <a href="{{ route('schoolfeespayment.create') }}"
                                    class="btn btn-outline-primary px-4">
                                        @lang('localizationkeys.AddPayment')
                                    </a>
                                    @endif
                                </div>

                            </div>
                        </form>
                    </div>
                    <!-- Payments Table -->
                    <div id="studentTableContainer" class="bg-white card border shadow-sm p-3 mt-3">
                        <div class="card-body table-responsive">
                            <table class="table">
                                <thead>
                                    <tr>
                                        <th width="50">#</th>
                                        <th>@lang('localizationkeys.Students')</th>
                                        <th>@lang('localizationkeys.Class')</th>
                                        <th>@lang('localizationkeys.Month')</th>
                                        <th>@lang('localizationkeys.Amount')</th>
                                        <th>@lang('localizationkeys.Method')</th>
                                        <th>@lang('localizationkeys.Status')</th>
                                        <th width="180">@lang('localizationkeys.Actions')</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    @forelse($payments as $index => $payment)
                                        <tr>
                                            <td>{{ $payments->firstItem() + $index }}</td>
                                            <td>
                                                <div class="small">{{ $payment->student->first_name ?? '' }}</div>
                                            </td>
                                            <td>
                                                <div class="small">
                                                    {{ $payment->student->promotion->schoolClass->class_name ?? '' }}</div>
                                            </td>
                                            <td>{{ \Carbon\Carbon::parse($payment->payment_date)->format('M Y') }}</td>
                                            <td class="fw-bold">{{ number_format($payment->amount) }}</td>
                                            <td>
                                                <span class="badge bg-light text-dark">{{ $payment->payment_method }}</span>
                                            </td>
                                            <td>
                                                @php
                                                    $statusClass = [
                                                        'paid' => 'bg-success',
                                                        'unpaid' => 'bg-danger',
                                                    ][$payment->fees_status] ?? 'bg-secondary';
                                                @endphp
                                                <span class="badge {{ $statusClass }}">
                                                    {{ ucfirst(str_replace(['1st', '2nd', '3rd'], ['1st ', '2nd ', '3rd '], $payment->fees_status)) }}
                                                </span>
                                            </td>
                                            <td>
                                                <div class="d-flex gap-1">
                                                    <a href="{{ route('schoolfeespayment.show', $payment->id) }}"
                                                        class="btn btn-sm btn-outline-primary" title="View">
                                                        @lang('localizationkeys.View')
                                                    </a>
                                                    @if(auth()->user()->role == 'Admin' || auth()->user()->role == 'SysAdmin')
                                                    <a href="{{ route('schoolfeespayment.edit', $payment->id) }}"
                                                        class="btn btn-sm btn-outline-primary" title="Edit">
                                                        @lang('localizationkeys.Edit')
                                                    </a>
                                                    <form action="{{ route('schoolfeespayment.destroy', $payment->id) }}"
                                                        method="POST" class="d-inline">
                                                        @csrf
                                                        @method('DELETE')
                                                        <button type="submit" class="btn btn-sm btn-outline-danger"
                                                            title="Delete" onclick="return confirm('Are you sure?')">
                                                            @lang('localizationkeys.Delete')
                                                        </button>
                                                    </form>
                                                    @endif
                                                </div>
                                            </td>
                                        </tr>
                                    @empty
                                        <tr>
                                            <td colspan="7" class="text-center text-muted py-4">
                                                <i class="bi bi-info-circle me-1"></i>
                                                @lang('localizationkeys.NoDataFound')
                                            </td>
                                        </tr>
                                    @endforelse
                                </tbody>
                            </table>
                            {{$payments->links()}}
                        </div>
                        <div class="text-end mt-2 me-2">
                            <strong>@lang('localizationkeys.TotalAmount'): </strong>
                            <span class="text-success fw-bold">{{ number_format($totalAmount) }}
                                @lang('localizationkeys.MMK')</span>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
@endsection