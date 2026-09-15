@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')
            <div class="col mt-3">
                <!-- Header -->
                <div class="d-flex  justify-content-between align-items-center my-2 pb-3">
                    <p class="mb-0 fw-bold font-size-custom ">
                        @lang('localizationkeys.TeacherFeesPayment')
                    </p>
                 
                </div>
                  @if (session()->has('success'))
                            <div class="alert alert-success alert-dismissible fade show" role="alert">
                                {{ session('success') }}
                                <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                            </div>
                        @endif
                <!-- Filter Section -->
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                 
                    <div class="mb-3 rounded">
                        <form method="GET" action="{{ route('teacherfeespayment.list') }}">
                            <div class="row g-2">
                                <div class="col-md-3">
                                    <select name="month" class="form-select" onchange="this.form.submit()">
                                        <option value="">@lang('localizationkeys.SelectMonth')</option>
                                        <option value="01" {{ request('month') == '01' ? 'selected' : '' }}>January</option>
                                        <option value="02" {{ request('month') == '02' ? 'selected' : '' }}>February</option>
                                        <option value="03" {{ request('month') == '03' ? 'selected' : '' }}>March</option>
                                        <option value="04" {{ request('month') == '04' ? 'selected' : '' }}>April</option>
                                        <option value="05" {{ request('month') == '05' ? 'selected' : '' }}>May</option>
                                        <option value="06" {{ request('month') == '06' ? 'selected' : '' }}>June</option>
                                        <option value="07" {{ request('month') == '07' ? 'selected' : '' }}>July</option>
                                        <option value="08" {{ request('month') == '08' ? 'selected' : '' }}>August</option>
                                        <option value="09" {{ request('month') == '09' ? 'selected' : '' }}>September</option>
                                        <option value="10" {{ request('month') == '10' ? 'selected' : '' }}>October</option>
                                        <option value="11" {{ request('month') == '11' ? 'selected' : '' }}>November</option>
                                        <option value="12" {{ request('month') == '12' ? 'selected' : '' }}>December</option>
                                    </select>
                                </div>
                                <div class="col d-flex justify-content-end align-items-center">
                                    @if(auth::user()->role === 'Admin' || auth::user()->role === 'Accountant')
                                    <a href="{{ route('teacherfeespayment.create') }}"
                                        class="btn btn-outline-primary btn px-4">
                                         @lang('localizationkeys.AddPayment')
                                    </a>
                                    @endif
                                </div>
                            </div>
                        </form>
                    </div>

                    <!-- Payment Table -->
                    <div id="studentTableContainer" class="bg-white card border shadow-sm p-3 mt-3">
                        <div class="card-body table-responsive">
                                <table class="table">
                                    <thead>
                                        <tr>
                                            <th width="50">#</th>
                                            <th>@lang('localizationkeys.Teacher')</th>
                                            <th>@lang('localizationkeys.Month')</th>
                                            <th>@lang('localizationkeys.Amount')</th>
                                            <th>@lang('localizationkeys.PaymentDate')</th>
                                            <th>@lang('localizationkeys.Status')</th>
                                            <th>@lang('localizationkeys.Method')</th>
                                            <th>@lang('localizationkeys.Remarks')</th>
                                            <th width="200">@lang('localizationkeys.Actions')</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        @forelse($payments as $index => $payment)
                                            <tr>
                                                <td>{{ $payments->firstItem() + $index }}</td>
                                                <td>{{ $payment->teacher->first_name ?? 'N/A' }}</td>
                                                <td>{{ \Carbon\Carbon::parse($payment->payment_for)->format('F Y') }}</td>
                                                <td class="fw-bold">{{ number_format($payment->amount) }}</td>
                                                <td>{{ \Carbon\Carbon::parse($payment->payment_date)->format('Y-m-d') }}</td>
                                                <td>
                                                    <span
                                                        class="badge 
                                                        @if($payment->fees_status === 'paid') bg-success
                                                        @elseif($payment->fees_status === 'unpaid') bg-warning text-dark
                                                        @else bg-secondary
                                                        @endif">
                                                        {{ ucfirst($payment->fees_status) }}
                                                    </span>
                                                </td>
                                                <td>
                                                    <span
                                                        class="badge bg-light text-dark">{{ $payment->payment_method ?? '-' }}</span>
                                                </td>
                                                <td>{{ $payment->remarks ?? '-' }}</td>
                                                <td>
                                                    <div class="d-flex gap-1">
                                                        <a href="{{ route('teacherfeespayment.show', $payment->id) }}"
                                                            class="btn btn-sm btn-outline-primary" title="View">
                                                            @lang('localizationkeys.View')
                                                        </a>
                                                        @if(auth()->user()->role === 'Admin')
                                                        <a href="{{ route('teacherfeespayment.edit', [$payment->id] + request()->query()) }}"
                                                            class="btn btn-sm btn-outline-primary" title="Edit">
                                                            @lang('localizationkeys.Edit')
                                                        </a>
                                                        <form action="{{ route('teacherfeespayment.destroy', $payment->id) }}"
                                                            method="POST" class="d-inline"
                                                            onsubmit="return confirm('Are you sure?')">
                                                            @csrf
                                                            @method('DELETE')
                                                            <button class="btn btn-sm btn-outline-danger" title="Delete">
                                                                @lang('localizationkeys.Delete')
                                                            </button>
                                                        </form>
                                                        @endif
                                                    </div>
                                                </td>
                                            </tr>
                                        @empty
                                            <tr>
                                                <td colspan="9" class="text-center">@lang('localizationkeys.NoDataFound')</td>
                                            </tr>
                                        @endforelse
                                    </tbody>
                                </table>
                                @if($payments->total() > 0)
                                    {{ $payments->appends(request()->query())->links() }}
                                @endif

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